using ExpensasPro.Data.Data;
using ExpensasPro.Data.Entities;
using ExpensasPro.Data.Enums;
using ExpensasPro.Services.DTOs.Consorcios;
using ExpensasPro.Services.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExpensasPro.Services.Services;

public class ConsorcioService : IConsorcioService
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public ConsorcioService(AppDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<IEnumerable<ConsorcioResponseDto>> GetAllAsync(ConsorcioFilterDto filter)
    {
        var pedido = await _context.Pedidos
            .AsNoTracking()
            .Where(p => p.Id == filter.PedidoId)
            .Select(p => new { p.Id, p.ContratoId })
            .FirstOrDefaultAsync();

        if (pedido is null)
            throw new KeyNotFoundException($"No se encontró el pedido con ID {filter.PedidoId}.");

        var query = _context.Consorcios
            .Include(c => c.Ciudad)
            .AsNoTracking()
            .Where(c => c.PedidoId == filter.PedidoId);
        
        if (!string.IsNullOrWhiteSpace(filter.Busqueda))
        {
            var termino = filter.Busqueda.Trim().ToLower();
            var esNumerico = int.TryParse(termino, out var codigoNumerico);

            query = query.Where(c =>
                c.Denominacion.ToLower().Contains(termino) ||
                (esNumerico && c.Codigo == codigoNumerico));
        }
        
        return await query
            .OrderBy(c => c.Codigo)
            .Select(c => new ConsorcioResponseDto
            {
                Id = c.Id,
                Codigo = c.Codigo,
                Denominacion = c.Denominacion,
                Domicilio = c.Domicilio,
                Cuit = c.Cuit,
                Cbu = c.Cbu,
                CbuCuit = c.CbuCuit,
                PedidoId = c.PedidoId,
                ContratoId = c.Pedido.ContratoId,
                ContratoDenominacion = c.Pedido.Contrato.Denominacion,
                CiudadId = c.CiudadId,
                CiudadNombre = c.Ciudad.Nombre,
                ProvinciaNombre = c.Ciudad.Provincia.Nombre,
                CondicionIvaId = c.CondicionIvaId,
                CondicionIvaDescripcion = c.CondicionIva.Descripcion,
                UnidadesFuncionales = c.UnidadesFuncionales,
                BarrioPrivado = c.BarrioPrivado,
                ProvinciaId = c.Ciudad.ProvinciaId
            })
            .ToListAsync();
    }
    
    public async Task<ConsorcioResponseDto?> GetByIdAsync(int id)
    {
        var consorcio = await _context.Consorcios
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new ConsorcioResponseDto
            {
                Id = c.Id,
                Codigo = c.Codigo,
                Denominacion = c.Denominacion,
                Domicilio = c.Domicilio,
                Cuit = c.Cuit,
                Cbu = c.Cbu,
                CbuCuit = c.CbuCuit,
                PedidoId = c.PedidoId,
                ContratoId = c.Pedido.ContratoId,
                ContratoDenominacion = c.Pedido.Contrato.Denominacion,
                CiudadId = c.CiudadId,
                CiudadNombre = c.Ciudad.Nombre,
                ProvinciaNombre = c.Ciudad.Provincia.Nombre,
                CondicionIvaId = c.CondicionIvaId,
                CondicionIvaDescripcion = c.CondicionIva.Descripcion,
                UnidadesFuncionales = c.UnidadesFuncionales,
                BarrioPrivado = c.BarrioPrivado,
                ProvinciaId = c.Ciudad.ProvinciaId
            })
            .FirstOrDefaultAsync();
        
        if (consorcio is null)
            return null;

        return consorcio;
    }
    
    public async Task<ConsorcioResponseDto> CreateAsync(CreateConsorcioDto dto)
    {
        var pedido = await _context.Pedidos
                         .Include(p => p.Consorcios)
                         .Include(p => p.HistorialCambios)
                         .FirstOrDefaultAsync(p => p.Id == dto.PedidoId)
                     ?? throw new ArgumentException($"El pedido con ID {dto.PedidoId} no existe.");
        
        var contrato = await _context.Contratos.FirstOrDefaultAsync(c => c.Id == pedido.ContratoId);
        if (contrato != null && !contrato.Activo)
            throw new InvalidOperationException($"El Contrato se encuentra inactivo.");

        if (pedido.Estado != PedidoEstado.Pendiente)
            throw new InvalidOperationException($"Solo se pueden crear consorcios en pedidos en estado 'Pendiente'. Estado actual del pedido: '{pedido.Estado}'.");

        var existeCodigo = pedido.Consorcios.Any(c => c.Codigo == dto.Codigo);
        if (existeCodigo)
            throw new InvalidOperationException($"Ya existe un consorcio registrado con el código '{dto.Codigo}'.");

        await ValidateReferencesAsync(dto.CiudadId, dto.CondicionIvaId);
        
        var consorcio = new Consorcio
        {
            Codigo = dto.Codigo,
            Denominacion = dto.Denominacion.Trim(),
            Domicilio = dto.Domicilio.Trim(),
            UnidadesFuncionales = dto.UnidadesFuncionales,
            Cuit = dto.Cuit?.Trim(),
            BarrioPrivado = dto.BarrioPrivado,
            Cbu = dto.Cbu?.Trim(),
            CbuCuit = dto.CbuCuit?.Trim(),
            PedidoId = dto.PedidoId,
            CiudadId = dto.CiudadId,
            CondicionIvaId = dto.CondicionIvaId
        };
        
        pedido.HistorialCambios.Add(new HistorialCambiosPedido()
        {
            PedidoId = pedido.Id,
            UsuarioId = _currentUser.UsuarioId.Value,
            FechaCambio = DateTime.Now,
            CodigoConsorcio = dto.Codigo,
            PropiedadCambio = "Creación",
            ValorPrevio = "-"
        });

        await _context.Consorcios.AddAsync(consorcio);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(consorcio.Id))!;
    }
    
    public async Task<ConsorcioResponseDto?> UpdateAsync(int id, UpdateConsorcioDto dto)
    {
        var consorcio = await _context.Consorcios
            .Include(c => c.Pedido)
            .Include(c => c.Ciudad).ThenInclude(ciu => ciu.Provincia)
            .Include(c => c.CondicionIva)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (consorcio is null)
            return null;

        var usuarioId = _currentUser.UsuarioId
                        ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");
        
        var contrato = await _context.Contratos.FirstOrDefaultAsync(c => c.Id == consorcio.Pedido.ContratoId);
        if (contrato != null && !contrato.Activo)
            throw new InvalidOperationException($"El Contrato se encuentra inactivo.");

        if (consorcio.Pedido.Estado != PedidoEstado.Pendiente)
            throw new InvalidOperationException($"Solo se pueden editar consorcios cuyo pedido se encuentre en estado 'Pendiente'. Estado actual del pedido: '{consorcio.Pedido.Estado}'.");
        
        var nuevaCiudad = consorcio.CiudadId == dto.CiudadId
            ? consorcio.Ciudad
            : await _context.Ciudades.Include(c => c.Provincia).FirstOrDefaultAsync(c => c.Id == dto.CiudadId)
              ?? throw new ArgumentException($"La ciudad con ID {dto.CiudadId} no existe.");

        var nuevaCondicionIva = consorcio.CondicionIvaId == dto.CondicionIvaId
            ? consorcio.CondicionIva
            : await _context.CondicionesIva.FirstOrDefaultAsync(c => c.Id == dto.CondicionIvaId)
              ?? throw new ArgumentException($"La condición de IVA con ID {dto.CondicionIvaId} no existe.");

        var cambios = new List<HistorialCambiosPedido>();
        var ahora = DateTime.Now;
        
        void RegistrarSiCambio(string propiedad, string? valorActual, string? valorNuevo)
        {
            var actual = valorActual?.Trim() ?? string.Empty;
            var nuevo = valorNuevo?.Trim() ?? string.Empty;

            if (!string.Equals(actual, nuevo, StringComparison.Ordinal))
            {
                cambios.Add(new HistorialCambiosPedido
                {
                    PedidoId = consorcio.PedidoId,
                    UsuarioId = usuarioId,
                    FechaCambio = ahora,
                    CodigoConsorcio = dto.Codigo,
                    PropiedadCambio = propiedad,
                    ValorPrevio = actual.Length > 500 ? actual[..500] : actual,
                });
            }
        }
        
        RegistrarSiCambio("Denominación", consorcio.Denominacion, dto.Denominacion);
        RegistrarSiCambio("Domicilio", consorcio.Domicilio, dto.Domicilio);
        RegistrarSiCambio("Unidades Funcionales", $"{consorcio.UnidadesFuncionales}", $"{dto.UnidadesFuncionales}");
        RegistrarSiCambio("Ciudad",
            $"{consorcio.Ciudad.Nombre} ({consorcio.Ciudad.Provincia.Nombre})",
            $"{nuevaCiudad.Nombre} ({nuevaCiudad.Provincia.Nombre})");
        RegistrarSiCambio("Condición de IVA", consorcio.CondicionIva.Descripcion, nuevaCondicionIva.Descripcion);
        RegistrarSiCambio("CUIT", consorcio.Cuit, dto.Cuit);
        RegistrarSiCambio("CBU", consorcio.Cbu, dto.Cbu);
        RegistrarSiCambio("CUIT del CBU", consorcio.CbuCuit, dto.CbuCuit);
        RegistrarSiCambio("Barrio Privado", consorcio.BarrioPrivado ? "Sí" : "No", dto.BarrioPrivado ? "Sí" : "No");
        
        consorcio.Denominacion = dto.Denominacion.Trim();
        consorcio.Domicilio = dto.Domicilio.Trim();
        consorcio.UnidadesFuncionales = dto.UnidadesFuncionales;
        consorcio.Cuit = dto.Cuit.Trim();
        consorcio.Cbu = dto.Cbu.Trim();
        consorcio.CbuCuit = dto.CbuCuit.Trim();
        consorcio.BarrioPrivado = dto.BarrioPrivado;
        consorcio.CiudadId = dto.CiudadId;
        consorcio.CondicionIvaId = dto.CondicionIvaId;
        
        if (cambios.Count > 0)
        {
            await _context.HistorialCambiosPedidos.AddRangeAsync(cambios);
        }

        await _context.SaveChangesAsync();

        return await GetByIdAsync(consorcio.Id);
    }
    
    public async Task<bool> DeleteAsync(int id)
    {
        var consorcio = await _context.Consorcios
            .Include(c => c.Pedido)
            .ThenInclude(c => c.HistorialCambios)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (consorcio is null)
            return false;
        
        var usuarioId = _currentUser.UsuarioId
                        ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");
        
        var contrato = await _context.Contratos.FirstOrDefaultAsync(c => c.Id == consorcio.Pedido.ContratoId);
        if (contrato != null && !contrato.Activo)
            throw new InvalidOperationException($"El Contrato se encuentra inactivo.");
        
        var pedido = await _context.Pedidos
            .Include(x => x.HistorialCambios)
            .FirstOrDefaultAsync(x => x.Id == consorcio.PedidoId);

        if (consorcio.Pedido.Estado != PedidoEstado.Pendiente)
            throw new InvalidOperationException($"Solo se pueden eliminar consorcios cuyo pedido se encuentre en estado 'Pendiente'. Estado actual del pedido: '{consorcio.Pedido.Estado}'.");

        var expensas = await _context.Expensas
            .AsNoTracking()
            .Where(e =>
                e.ContratoId == consorcio.Pedido.ContratoId &&
                e.ConsorcioId == consorcio.Id)
            .ToListAsync();

        var tieneDeudaVigente = expensas.Any(e => e.UltimoVencimiento >= DateTime.Now);

        if (tieneDeudaVigente)
            throw new InvalidOperationException("No se puede eliminar el consorcio porque posee deuda vigente.");
        
        pedido.HistorialCambios.Add(new HistorialCambiosPedido()
        {
            PedidoId = pedido.Id,
            UsuarioId = usuarioId,
            FechaCambio = DateTime.Now,
            CodigoConsorcio = consorcio.Codigo,
            PropiedadCambio = "Eliminación",
            ValorPrevio = "-"
        });

        _context.Consorcios.Remove(consorcio);
        await _context.SaveChangesAsync();

        return true;
    }
    
    private async Task ValidateReferencesAsync(int ciudadId, int condicionIvaId)
    {
        if (!await _context.Ciudades.AnyAsync(c => c.Id == ciudadId))
            throw new ArgumentException($"La ciudad con ID {ciudadId} no existe.");

        if (!await _context.CondicionesIva.AnyAsync(c => c.Id == condicionIvaId))
            throw new ArgumentException($"La condición de IVA con ID {condicionIvaId} no existe.");
    }
}