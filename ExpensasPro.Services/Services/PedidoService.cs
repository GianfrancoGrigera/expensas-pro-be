using ClosedXML.Excel;
using ExpensasPro.Data.Data;
using ExpensasPro.Data.Entities;
using ExpensasPro.Data.Enums;
using ExpensasPro.Services.DTOs.Pedidos;
using ExpensasPro.Services.Extensions;
using ExpensasPro.Services.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExpensasPro.Services.Services;

public class PedidoService : IPedidoService
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public PedidoService(AppDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }
    
    public async Task<IEnumerable<PedidoResponseDto>> GetAllAsync(PedidoFilterDto filter)
    {
        var query = _context.Pedidos
            .AsNoTracking()
            .AsQueryable();
        
        if (filter.PedidoId.HasValue)
        {
            query = query.Where(p => p.Id == filter.PedidoId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Contrato))
        {
            var termino = filter.Contrato.Trim().ToLower();
            query = query.Where(p =>
                p.Contrato.Codigo.ToString().ToLower().Contains(termino) ||
                p.Contrato.Denominacion.ToLower().Contains(termino));
        }

        if (filter.Estado.HasValue)
        {
            query = query.Where(p => p.Estado == filter.Estado.Value);
        }

        return await query
            .OrderByDescending(p => p.Id)
            .Select(p => new PedidoResponseDto
            {
                Id = p.Id,
                ContratoId = p.ContratoId,
                ContratoCodigo = p.Contrato.Codigo,
                ContratoDenominacion = p.Contrato.Denominacion,
                Estado = p.Estado,
                FechaCreacion = p.FechaCreacion,
                FechaAprobacion = p.FechaAprobacion,
                CantidadConsorcios = p.Consorcios.Count
            })
            .ToListAsync();
    }
    
    public async Task<PedidoResponseDto?> GetByIdAsync(int id)
    {
        var pedido = await _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Contrato)
            .Include(p => p.Consorcios)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pedido is null) return null;

        return new PedidoResponseDto
        {
            Id = pedido.Id,
            ContratoId = pedido.ContratoId,
            ContratoDenominacion = pedido.Contrato.Denominacion,
            Estado = pedido.Estado,
            FechaCreacion = pedido.FechaCreacion,
            CantidadConsorcios = pedido.Consorcios.Count
        };
    }
    
    public async Task<PedidoResponseDto> CreateAsync(CreatePedidoDto dto)
    {
        if (!_currentUser.IsAdmin)
            throw new UnauthorizedAccessException("No puedes crear pedidos para otro contrato.");

        var existeContrato = await _context.Contratos.AnyAsync(c => c.Id == dto.ContratoId);
        if (!existeContrato)
            throw new ArgumentException($"El contrato con ID {dto.ContratoId} no existe.");

        var pedido = new Pedido
        {
            ContratoId = dto.ContratoId,
            Estado = dto.Estado,
            FechaCreacion = DateTime.Now,
            FechaAprobacion = null
        };

        await _context.Pedidos.AddAsync(pedido);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(pedido.Id))!;
    }
    
    public async Task<IEnumerable<HistorialPedidoDto>> GetHistoricalsAsync(int pedidoId)
    {
        var pedido = await _context.Pedidos
            .AsNoTracking()
            .Where(p => p.Id == pedidoId)
            .Select(p => new { p.Id, p.ContratoId })
            .FirstOrDefaultAsync();

        if (pedido is null)
            throw new KeyNotFoundException($"No se encontró el pedido con ID {pedidoId}.");

        var cambiosPedido = await _context.HistorialCambiosPedidos
            .AsNoTracking()
            .Where(h => h.PedidoId == pedidoId)
            .Select(h => new HistorialPedidoDto
            {
                Id = h.Id,
                FechaCambio = h.FechaCambio,
                UsuarioId = h.UsuarioId,
                UsuarioNombre = $"{h.Usuario.Nombre} {h.Usuario.Apellido}".Trim(),
                CodigoConsorcio = h.CodigoConsorcio.ToString() ?? "-",
                PropiedadCambio = h.PropiedadCambio,
                ValorPrevio = h.ValorPrevio
            })
            .OrderByDescending(p => p.FechaCambio)
            .ToListAsync();
        
        return cambiosPedido;
    }
    
    public async Task<bool> ActivateAsync(int id)
    {
        var pedido = await _context.Pedidos.FirstOrDefaultAsync(p => p.Id == id);
        if (pedido is null)
            return false;

        var usuarioId = _currentUser.UsuarioId
            ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");
        
        var contrato = await _context.Contratos.FirstOrDefaultAsync(c => c.Id == pedido.ContratoId);
        if (contrato != null && !contrato.Activo)
            throw new InvalidOperationException($"El Contrato se encuentra inactivo.");

        if (pedido.Estado != PedidoEstado.Pendiente)
            throw new InvalidOperationException($"Solo se pueden activar pedidos en estado 'Pendiente'. Estado actual: '{pedido.Estado}'.");

        var ahora = DateTime.Now;
        var estadoPrevio = pedido.Estado;

        // Si el contrato ya tiene otro pedido en estado "Activo", pasarlo a "Inactivo"
        var pedidosActivosAnteriores = await _context.Pedidos
            .Where(p => p.ContratoId == pedido.ContratoId &&
                        p.Id != pedido.Id &&
                        p.Estado == PedidoEstado.Activo)
            .ToListAsync();

        foreach (var anterior in pedidosActivosAnteriores)
        {
            var estadoAnterior = anterior.Estado;
            anterior.Estado = PedidoEstado.Inactivo;

            await _context.HistorialCambiosPedidos.AddAsync(new HistorialCambiosPedido
            {
                PedidoId = anterior.Id,
                UsuarioId = usuarioId,
                PropiedadCambio = "Estado",
                ValorPrevio = estadoAnterior.MapToText(),
                FechaCambio = ahora
            });
        }

        pedido.Estado = PedidoEstado.Activo;
        pedido.FechaAprobacion = ahora;

        await _context.HistorialCambiosPedidos.AddAsync(new HistorialCambiosPedido
        {
            PedidoId = pedido.Id,
            UsuarioId = usuarioId,
            PropiedadCambio = "Estado",
            ValorPrevio = estadoPrevio.MapToText(),
            FechaCambio = ahora
        });

        await _context.SaveChangesAsync();
        return true;
    }
    
    public async Task<bool> CancelAsync(int id)
    {
        var pedido = await _context.Pedidos.FirstOrDefaultAsync(p => p.Id == id);
        if (pedido is null)
            return false;

        var usuarioId = _currentUser.UsuarioId
                        ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");
        
        var contrato = await _context.Contratos.FirstOrDefaultAsync(c => c.Id == pedido.ContratoId);
        if (contrato != null && !contrato.Activo)
            throw new InvalidOperationException($"El Contrato se encuentra inactivo.");

        if (pedido.Estado != PedidoEstado.Pendiente)
            throw new InvalidOperationException($"Solo se pueden anular pedidos en estado 'Pendiente'. Estado actual: '{pedido.Estado}'.");
        
        var contratoTienePedidoActivo = await _context.Pedidos.AnyAsync(p =>
            p.ContratoId == pedido.ContratoId &&
            p.Id != pedido.Id &&
            p.Estado == PedidoEstado.Activo);

        if (!contratoTienePedidoActivo)
            throw new InvalidOperationException("No se puede anular el pedido porque el contrato no posee ningún pedido en estado 'Activo'.");

        var expensas = await _context.Expensas
            .AsNoTracking()
            .Where(e => e.Consorcio.PedidoId == id)
            .ToListAsync();

        var tieneConsorciosConDeuda = expensas.Any(e => e.UltimoVencimiento >= DateTime.Now);

        if (tieneConsorciosConDeuda)
            throw new InvalidOperationException("No se puede anular el pedido porque posee consorcios con deuda vigente.");

        var estadoPrevio = pedido.Estado;
        pedido.Estado = PedidoEstado.Cancelado;

        await _context.HistorialCambiosPedidos.AddAsync(new HistorialCambiosPedido
        {
            PedidoId = pedido.Id,
            UsuarioId = usuarioId,
            PropiedadCambio = "Estado",
            ValorPrevio = estadoPrevio.MapToText(),
            FechaCambio = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        return true;
    }
    
    public async Task<PedidoResponseDto?> DuplicateAsync(int id, bool confirmarConDeuda = false)
    {
        var pedidoOrigen = await _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Consorcios)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pedidoOrigen is null)
            return null;

        var usuarioId = _currentUser.UsuarioId
            ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");
        
        var contrato = await _context.Contratos.FirstOrDefaultAsync(c => c.Id == pedidoOrigen.ContratoId);
        if (contrato != null && !contrato.Activo)
            throw new InvalidOperationException($"El Contrato se encuentra inactivo.");

        if (pedidoOrigen.Estado == PedidoEstado.Pendiente)
            throw new InvalidOperationException("No se puede duplicar un pedido que se encuentra en estado 'Pendiente'.");

        var clienteTienePedidoPendiente = await _context.Pedidos.AnyAsync(p =>
            p.ContratoId == pedidoOrigen.ContratoId &&
            p.Estado == PedidoEstado.Pendiente);

        if (clienteTienePedidoPendiente)
            throw new InvalidOperationException("El contrato ya posee un pedido en estado 'Pendiente'. Debe activarlo o anularlo antes de duplicar otro.");

        var ahora = DateTime.Now;
        
        if (!confirmarConDeuda)
        {
            var expensas = await _context.Expensas
                .AsNoTracking()
                .Where(e => e.Consorcio.PedidoId == id)
                .ToListAsync();

            var tieneDeudaVigente = expensas.Any(e => e.UltimoVencimiento >= ahora);

            if (tieneDeudaVigente)
                throw new DeudaVigenteConfirmationException("El pedido seleccionado posee deuda vigente. ¿Desea duplicar el pedido igualmente?");
        }
        
        // 5. Crear el nuevo pedido en estado "Pendiente" clonando los consorcios del pedido origen
        var nuevoPedido = new Pedido
        {
            ContratoId = pedidoOrigen.ContratoId,
            Estado = PedidoEstado.Pendiente,
            FechaCreacion = ahora,
            FechaAprobacion = null,
            Consorcios = pedidoOrigen.Consorcios.Select(c => new Consorcio
            {
                Codigo = c.Codigo,
                Denominacion = c.Denominacion,
                Domicilio = c.Domicilio,
                UnidadesFuncionales = c.UnidadesFuncionales,
                Cuit = c.Cuit,
                Cbu = c.Cbu,
                CbuCuit = c.CbuCuit,
                CiudadId = c.CiudadId,
                CondicionIvaId = c.CondicionIvaId,
                BarrioPrivado = c.BarrioPrivado
            }).ToList(),
            HistorialCambios = new List<HistorialCambiosPedido>
            {
                new()
                {
                    UsuarioId = usuarioId,
                    PropiedadCambio = "Creación (Duplicación)",
                    ValorPrevio = $"Pedido origen #{pedidoOrigen.Id}",
                    FechaCambio = ahora
                }
            }
        };

        await _context.Pedidos.AddAsync(nuevoPedido);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(nuevoPedido.Id);
    }

    public async Task<byte[]> ExportConsorciosAsync(int pedidoId, string? search)
    {
        var query = _context.Consorcios
            .AsNoTracking()
            .Include(c => c.Ciudad)
            .ThenInclude(ci => ci.Provincia)
            .Where(c => c.PedidoId == pedidoId);
        
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c =>
                c.Codigo.ToString().Contains(term) ||
                c.Denominacion.ToLower().Contains(term) ||
                c.Domicilio.ToLower().Contains(term));
        }
        
        var consorcios = await query
            .OrderBy(c => c.Codigo)
            .ToListAsync();
        
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Consorcios");
        
        var headers = new[]
        {
            "Código",
            "CUIT",
            "Denominación",
            "Dirección",
            "Código Postal",
            "Localidad y Provincia",
            "CBU",
            "CUIT de CBU",
            "Unidades Funcionales"
        };
        
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#E3F2FD");
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }
        
        int row = 2;
        foreach (var c in consorcios)
        {
            var localidadProvincia = c.Ciudad != null
                ? $"{c.Ciudad.Nombre}{(c.Ciudad.Provincia != null ? ", " + c.Ciudad.Provincia.Nombre : "")}"
                : string.Empty;

            ws.Cell(row, 1).Value = c.Codigo;
            ws.Cell(row, 2).Value = c.Cuit ?? string.Empty;
            ws.Cell(row, 3).Value = c.Denominacion;
            ws.Cell(row, 4).Value = c.Domicilio;
            ws.Cell(row, 5).Value = c.Ciudad?.CodigoPostal ?? string.Empty;
            ws.Cell(row, 6).Value = localidadProvincia;
            ws.Cell(row, 7).Value = c.Cbu ?? string.Empty;
            ws.Cell(row, 8).Value = c.CbuCuit ?? string.Empty;
            ws.Cell(row, 9).Value = c.UnidadesFuncionales?.ToString() ?? string.Empty;

            // Evitar que Excel convierta CUIT o CBU a notación científica
            ws.Cell(row, 2).Style.NumberFormat.Format = "@";
            ws.Cell(row, 7).Style.NumberFormat.Format = "@";
            ws.Cell(row, 8).Style.NumberFormat.Format = "@";

            row++;
        }
        
        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        var content = stream.ToArray();
        
        return content;
    }

    public async Task<byte[]> GenerateAnexoAsync(int pedidoId)
    {
        var pedido = await _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Contrato)
            .ThenInclude(c => c.Ciudad)
            .ThenInclude(ci => ci.Provincia)
            .Include(p => p.Consorcios)
            .ThenInclude(co => co.Ciudad)
            .ThenInclude(ci => ci.Provincia)
            .FirstOrDefaultAsync(p => p.Id == pedidoId);

        if (pedido is null)
            throw new InvalidOperationException($"No se encontró el pedido con ID {pedidoId}.");
        
        var generator = new AnexoPdfGenerator();
        var pdfBytes = generator.Generar(pedido);
        
        return pdfBytes;
    }
    
    public class DeudaVigenteConfirmationException : Exception
    {
        public DeudaVigenteConfirmationException(string message) : base(message) { }
    }
}