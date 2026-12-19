using ExpensasPro.Api.Data;
using ExpensasPro.Api.DTOs.Contratos;
using ExpensasPro.Api.Entities;
using ExpensasPro.Api.Enums;
using ExpensasPro.Api.Extensions;
using ExpensasPro.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExpensasPro.Api.Services;

public class ContratoService : IContratoService
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public ContratoService(AppDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<IEnumerable<ContratoResponseDto>> GetAllAsync(ContratoFilterDto filter)
    {
        var query = _context.Contratos
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Busqueda))
        {
            var termino = filter.Busqueda.Trim().ToLower();

            query = query.Where(c =>
                c.Denominacion.ToLower().Contains(termino) ||
                c.Codigo.ToLower().Contains(termino));
        }

        if (filter.Activo.HasValue)
        {
            query = query.Where(c => c.Activo == filter.Activo.Value);
        }

        if (filter.ProvinciaId.HasValue)
        {
            query = query.Where(c => c.Ciudad.ProvinciaId == filter.ProvinciaId.Value);
        }

        return await query
            .OrderBy(c => c.Codigo)
            .Select(c => new ContratoResponseDto
            {
                Id = c.Id,
                Codigo = c.Codigo,
                Denominacion = c.Denominacion,
                Domicilio = c.Domicilio,
                Telefono = c.Telefono,
                EmailPrincipal = c.EmailPrincipal,
                PersonaContacto = c.PersonaContacto,
                EmailAdministrador = c.EmailAdministrador,
                Cuit = c.Cuit,
                Cbu = c.Cbu,
                DomicilioPuntoPago = c.DomicilioPuntoPago,
                Activo = c.Activo,
                CiudadId = c.CiudadId,
                CiudadNombre = c.Ciudad.Nombre,
                ProvinciaId = c.Ciudad.ProvinciaId,
                ProvinciaNombre = c.Ciudad.Provincia.Nombre,
                CondicionIvaId = c.CondicionIvaId,
                CondicionIvaDescripcion = c.CondicionIva.Descripcion,
                UsuarioRepresentanteId = c.UsuarioRepresentanteId,
                UsuarioRepresentanteNombre = $"{c.UsuarioRepresentante.Nombre} {c.UsuarioRepresentante.Apellido}".Trim()
            })
            .ToListAsync();
    }

    public async Task<ContratoResponseDto?> GetByIdAsync(int id)
    {
        return await _context.Contratos
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new ContratoResponseDto
            {
                Id = c.Id,
                // Sección 1: Datos Generales
                Codigo = c.Codigo,
                Denominacion = c.Denominacion,
                Domicilio = c.Domicilio,
                CiudadId = c.CiudadId,
                CiudadNombre = c.Ciudad.Nombre,
                ProvinciaId = c.Ciudad.ProvinciaId,
                ProvinciaNombre = c.Ciudad.Provincia.Nombre,
                Telefono = c.Telefono,
                EmailPrincipal = c.EmailPrincipal,
                PersonaContacto = c.PersonaContacto,
                UsuarioRepresentanteId = c.UsuarioRepresentanteId,
                UsuarioRepresentanteNombre = $"{c.UsuarioRepresentante.Nombre} {c.UsuarioRepresentante.Apellido}".Trim(),
                EmailAdministrador = c.EmailAdministrador,
                EnvioBoleta = c.EnvioBoleta,
                Activo = c.Activo,

                // Sección 2: Datos de Pagos
                CondicionIvaId = c.CondicionIvaId,
                CondicionIvaDescripcion = c.CondicionIva.Descripcion,
                Cuit = c.Cuit,
                MedioPagoEfectivo = c.MedioPagoEfectivo,
                MedioPagoTransferencia = c.MedioPagoTransferencia,
                Cbu = c.Cbu,
                DomicilioPuntoPago = c.DomicilioPuntoPago,
            })
            .FirstOrDefaultAsync();
    }
    
    public async Task<ContratoResponseDto> CreateAsync(CreateContratoDto dto)
    {
        var codigoNormalizado = dto.Codigo.Trim().ToUpper();
        
        if (await _context.Contratos.AnyAsync(c => c.Codigo.ToUpper() == codigoNormalizado))
            throw new InvalidOperationException($"Ya existe un contrato registrado con el código '{codigoNormalizado}'.");
        
        var usuarioId = _currentUser.UsuarioId
                        ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");
        
        if (!await _context.Ciudades.AnyAsync(c => c.Id == dto.CiudadId))
            throw new ArgumentException($"La ciudad con ID {dto.CiudadId} no existe.");

        if (!await _context.CondicionesIva.AnyAsync(c => c.Id == dto.CondicionIvaId))
            throw new ArgumentException($"La condición de IVA con ID {dto.CondicionIvaId} no existe.");

        var representante = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.UsuarioRepresentanteId && u.Activo)
                            ?? throw new ArgumentException($"El usuario representante con ID {dto.UsuarioRepresentanteId} no existe o está inactivo.");

        // 3. Instanciar el Contrato junto con su Pedido inicial en estado "Pendiente"
        var contrato = new Contrato
        {
            Codigo = codigoNormalizado,
            Denominacion = dto.Denominacion.Trim(),
            Domicilio = dto.Domicilio.Trim(),
            CiudadId = dto.CiudadId,
            Telefono = dto.Telefono.Trim(),
            EmailPrincipal = dto.EmailPrincipal.Trim(),
            PersonaContacto = dto.PersonaContacto.Trim(),
            UsuarioRepresentanteId = dto.UsuarioRepresentanteId,
            EmailAdministrador = dto.EmailAdministrador.Trim(),
            EnvioBoleta = dto.EnvioBoletaUsuarioFinal,
            CondicionIvaId = dto.CondicionIvaId,
            Cuit = dto.Cuit.Trim(),
            MedioPagoEfectivo = dto.MedioPagoEfectivo,
            MedioPagoTransferencia = dto.MedioPagoTransferencia,
            Cbu = dto.MedioPagoTransferencia ? dto.Cbu?.Trim() ?? string.Empty : string.Empty,
            DomicilioPuntoPago = dto.MedioPagoEfectivo ? dto.DomicilioPuntoPago?.Trim() ?? string.Empty : string.Empty,
            Activo = true,
            HistorialCambios = new List<HistorialCambiosContrato>()
            {
                new HistorialCambiosContrato
                {
                    UsuarioId = usuarioId,
                    FechaCambio = DateTime.Now,
                    Seccion = "-",
                    Campo = "Creación",
                    ValorPrevio = "-"
                }
            }
        };

        await _context.Contratos.AddAsync(contrato);
        await _context.SaveChangesAsync();

        var pedido = new Pedido
        {
            ContratoId = contrato.Id,
            FechaCreacion = DateTime.Now,
            FechaAprobacion = null,
            Estado = PedidoEstado.Pendiente
        };
        
        await _context.Pedidos.AddAsync(pedido);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(contrato.Id))!;
    }
    
    public async Task<ContratoResponseDto?> UpdateAsync(int id, UpdateContratoDto dto)
    {
        var contrato = await _context.Contratos
            .Include(c => c.Ciudad).ThenInclude(ciu => ciu.Provincia)
            .Include(c => c.CondicionIva)
            .Include(c => c.UsuarioRepresentante)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contrato is null) return null;

        var usuarioId = _currentUser.UsuarioId
            ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");
        
        var nuevaCiudad = contrato.CiudadId == dto.CiudadId
            ? contrato.Ciudad
            : await _context.Ciudades.Include(c => c.Provincia).FirstOrDefaultAsync(c => c.Id == dto.CiudadId)
              ?? throw new ArgumentException($"La ciudad con ID {dto.CiudadId} no existe.");

        var nuevaCondicionIva = contrato.CondicionIvaId == dto.CondicionIvaId
            ? contrato.CondicionIva
            : await _context.CondicionesIva.FirstOrDefaultAsync(c => c.Id == dto.CondicionIvaId)
              ?? throw new ArgumentException($"La condición de IVA con ID {dto.CondicionIvaId} no existe.");

        var nuevoRepresentante = contrato.UsuarioRepresentanteId == dto.UsuarioRepresentanteId
            ? contrato.UsuarioRepresentante
            : await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.UsuarioRepresentanteId && u.Activo)
              ?? throw new ArgumentException($"El usuario representante con ID {dto.UsuarioRepresentanteId} no existe o está inactivo.");

        var cambios = new List<HistorialCambiosContrato>();
        var ahora = DateTime.UtcNow;

        void ValidateChange(string seccion, string campo, string? valorActual, string? valorNuevo)
        {
            var actualNormalizado = valorActual?.Trim() ?? string.Empty;
            var nuevoNormalizado = valorNuevo?.Trim() ?? string.Empty;

            if (!string.Equals(actualNormalizado, nuevoNormalizado, StringComparison.Ordinal))
            {
                cambios.Add(new HistorialCambiosContrato
                {
                    ContratoId = contrato.Id,
                    UsuarioId = usuarioId,
                    Seccion = seccion,
                    Campo = campo,
                    ValorPrevio = actualNormalizado.Length > 500
                        ? actualNormalizado[..500]
                        : actualNormalizado,
                    FechaCambio = ahora
                });
            }
        }
        
        // --- Sección 1: Datos Generales ---
        ValidateChange("Datos Generales", "Denominación", contrato.Denominacion, dto.Denominacion);
        ValidateChange("Datos Generales", "Domicilio", contrato.Domicilio, dto.Domicilio);
        ValidateChange("Datos Generales", "Ciudad",
            $"{contrato.Ciudad.Nombre} ({contrato.Ciudad.Provincia.Nombre})",
            $"{nuevaCiudad.Nombre} ({nuevaCiudad.Provincia.Nombre})");
        ValidateChange("Datos Generales", "Teléfono", contrato.Telefono, dto.Telefono);
        ValidateChange("Datos Generales", "Email Principal", contrato.EmailPrincipal, dto.EmailPrincipal);
        ValidateChange("Datos Generales", "Persona de Contacto", contrato.PersonaContacto, dto.PersonaContacto);
        ValidateChange("Datos Generales", "Representante",
            $"{contrato.UsuarioRepresentante.Nombre} {contrato.UsuarioRepresentante.Apellido}".Trim(),
            $"{nuevoRepresentante.Nombre} {nuevoRepresentante.Apellido}".Trim());
        ValidateChange("Datos Generales", "Email Administrador", contrato.EmailAdministrador, dto.EmailAdministrador);
        ValidateChange("Datos Generales", "Envío Boleta",
            contrato.EnvioBoleta ? "Sí" : "No",
            dto.EnvioBoletaUsuarioFinal ? "Sí" : "No");

        // --- Sección 2: Datos de Pagos ---
        var cbuNuevo = dto.MedioPagoTransferencia ? dto.Cbu?.Trim() ?? string.Empty : string.Empty;
        var domicilioPagoNuevo = dto.MedioPagoEfectivo ? dto.DomicilioPuntoPago?.Trim() ?? string.Empty : string.Empty;

        ValidateChange("Datos de Pagos", "Condición de IVA",
            contrato.CondicionIva.Descripcion,
            nuevaCondicionIva.Descripcion);
        ValidateChange("Datos de Pagos", "CUIT", contrato.Cuit, dto.Cuit);
        ValidateChange("Datos de Pagos", "Medio Pago Efectivo",
            contrato.MedioPagoEfectivo ? "Sí" : "No",
            dto.MedioPagoEfectivo ? "Sí" : "No");
        ValidateChange("Datos de Pagos", "Medio Pago Transferencia",
            contrato.MedioPagoTransferencia ? "Sí" : "No",
            dto.MedioPagoTransferencia ? "Sí" : "No");
        ValidateChange("Datos de Pagos", "CBU Transferencia", contrato.Cbu, cbuNuevo);
        ValidateChange("Datos de Pagos", "Domicilio Punto de Pago", contrato.DomicilioPuntoPago, domicilioPagoNuevo);
        
        contrato.Denominacion = dto.Denominacion.Trim();
        contrato.Domicilio = dto.Domicilio.Trim();
        contrato.CiudadId = dto.CiudadId;
        contrato.Telefono = dto.Telefono.Trim();
        contrato.EmailPrincipal = dto.EmailPrincipal.Trim();
        contrato.PersonaContacto = dto.PersonaContacto.Trim();
        contrato.UsuarioRepresentanteId = dto.UsuarioRepresentanteId;
        contrato.EmailAdministrador = dto.EmailAdministrador.Trim();
        contrato.EnvioBoleta = dto.EnvioBoletaUsuarioFinal;

        contrato.CondicionIvaId = dto.CondicionIvaId;
        contrato.Cuit = dto.Cuit.Trim();
        contrato.MedioPagoEfectivo = dto.MedioPagoEfectivo;
        contrato.MedioPagoTransferencia = dto.MedioPagoTransferencia;
        contrato.Cbu = cbuNuevo;
        contrato.DomicilioPuntoPago = domicilioPagoNuevo;

        if (cambios.Count > 0)
        {
            await _context.HistorialCambiosContratos.AddRangeAsync(cambios);
        }

        await _context.SaveChangesAsync();

        return await GetByIdAsync(contrato.Id);
    }
    
    public async Task<IEnumerable<HistorialContratoDto>> GetHistoricalAsync(int contratoId)
    {
        var existeContrato = await _context.Contratos.AnyAsync(c => c.Id == contratoId);
        if (!existeContrato)
            throw new KeyNotFoundException($"No se encontró el contrato con ID {contratoId}.");

        return await _context.HistorialCambiosContratos
            .AsNoTracking()
            .Where(h => h.ContratoId == contratoId)
            .OrderByDescending(h => h.FechaCambio)
            .Select(h => new HistorialContratoDto
            {
                Id = h.Id,
                FechaCambio = h.FechaCambio,
                UsuarioId = h.UsuarioId,
                UsuarioNombre = $"{h.Usuario.Nombre} {h.Usuario.Apellido}".Trim(),
                Seccion = h.Seccion,
                Campo = h.Campo,
                ValorPrevio = h.ValorPrevio
            })
            .ToListAsync();
    }
    
    public async Task<bool> ValidateCodigoAsync(string codigo)
    {
        var codigoNormalizado = codigo.Trim().ToUpper();
        return await _context.Contratos.AnyAsync(c => c.Codigo.ToUpper() == codigoNormalizado);
    }
    
    public async Task<bool> DeactivateAsync(int id)
    {
        var contrato = await _context.Contratos.FirstOrDefaultAsync(c => c.Id == id);
        if (contrato is null)
            return false;

        var usuarioId = _currentUser.UsuarioId
            ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");

        if (!contrato.Activo)
            throw new InvalidOperationException("El contrato ya se encuentra desactivado.");

        var tieneGestionesActivas = await _context.Gestiones.AnyAsync(g =>
            g.ContratoId == id &&
            g.Estado != GestionEstado.Cerrada);

        if (tieneGestionesActivas)
            throw new InvalidOperationException("No se puede desactivar el contrato porque posee gestiones activas.");

        var expensas = await _context.Expensas
            .AsNoTracking()
            .Where(e => e.ContratoId == id)
            .ToListAsync();

        var tieneDeudaVigente = expensas.Any(e => e.UltimoVencimiento >= DateTime.Now);

        if (tieneDeudaVigente)
            throw new InvalidOperationException("No se puede desactivar el contrato porque posee deuda vigente.");

        var ahora = DateTime.Now;
        contrato.Activo = false;

        await _context.HistorialCambiosContratos.AddAsync(new HistorialCambiosContrato
        {
            ContratoId = contrato.Id,
            UsuarioId = usuarioId,
            Seccion = "Datos Generales",
            Campo = "Estado",
            ValorPrevio = "Activo",
            FechaCambio = ahora
        });

        await _context.SaveChangesAsync();
        return true;
    }
    
    public async Task<bool> ActivateAsync(int id)
    {
        var contrato = await _context.Contratos.FirstOrDefaultAsync(c => c.Id == id);
        if (contrato is null)
            return false;

        var usuarioId = _currentUser.UsuarioId
                        ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");

        if (contrato.Activo)
            throw new InvalidOperationException("El contrato ya se encuentra activo.");

        contrato.Activo = true;

        await _context.HistorialCambiosContratos.AddAsync(new HistorialCambiosContrato
        {
            ContratoId = contrato.Id,
            UsuarioId = usuarioId,
            Seccion = "Datos Generales",
            Campo = "Estado",
            ValorPrevio = "Inactivo",
            FechaCambio = DateTime.Now
        });

        await _context.SaveChangesAsync();
        return true;
    }
}