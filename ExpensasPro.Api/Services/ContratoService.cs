using ExpensasPro.Api.Data;
using ExpensasPro.Api.DTOs.Contratos;
using ExpensasPro.Api.Entities;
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

    public async Task<IEnumerable<ContratoResponseDto>> GetAllAsync()
    {
        var query = _context.Contratos
            .AsNoTracking()
            .Include(c => c.Ciudad).ThenInclude(ciu => ciu.Provincia)
            .Include(c => c.CondicionIva)
            .Include(c => c.UsuarioRepresentante)
            .AsQueryable();

        return await query
            .OrderBy(c => c.Denominacion)
            .Select(c => c.MapToDto())
            .ToListAsync();
    }

    public async Task<ContratoResponseDto?> GetByIdAsync(int id)
    {
        var contrato = await _context.Contratos
            .AsNoTracking()
            .Include(c => c.Ciudad).ThenInclude(ciu => ciu.Provincia)
            .Include(c => c.CondicionIva)
            .Include(c => c.UsuarioRepresentante)
            .FirstOrDefaultAsync(c => c.Id == id);

        return contrato is null ? null : contrato.MapToDto();
    }
    
    public async Task<ContratoResponseDto> CreateAsync(CreateContratoDto dto)
    {
        var contrato = new Contrato
        {
            Denominacion = dto.Denominacion.Trim(),
            Domicilio = dto.Domicilio.Trim(),
            Telefono = dto.Telefono.Trim(),
            EmailPrincipal = dto.EmailPrincipal.Trim(),
            PersonaContacto = dto.PersonaContacto.Trim(),
            EmailAdministrador = dto.EmailAdministrador.Trim(),
            Cuit = dto.Cuit.Trim(),
            Cbu = dto.Cbu.Trim(),
            DomicilioPuntoPago = dto.DomicilioPuntoPago.Trim(),
            CiudadId = dto.CiudadId,
            CondicionIvaId = dto.CondicionIvaId,
            UsuarioRepresentanteId = dto.UsuarioRepresentanteId
        };

        await _context.Contratos.AddAsync(contrato);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(contrato.Id))!;
    }
    
    public async Task<ContratoResponseDto?> UpdateAsync(int id, UpdateContratoDto dto)
    {
        var contrato = await _context.Contratos.FirstOrDefaultAsync(c => c.Id == id);
        if (contrato is null) return null;

        var usuarioId = _currentUser.UsuarioId
            ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");

        var cambios = new List<HistorialCambiosContrato>();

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
                    FechaCambio = DateTime.UtcNow
                });
            }
        }

        // 1. Detectar cambios por sección antes de mutar la entidad
        ValidateChange("Datos Generales", "Denominacion", contrato.Denominacion, dto.Denominacion);
        ValidateChange("Datos Generales", "Domicilio", contrato.Domicilio, dto.Domicilio);
        ValidateChange("Datos Generales", "CiudadId", contrato.CiudadId.ToString(), dto.CiudadId.ToString());
        ValidateChange("Contacto", "Telefono", contrato.Telefono, dto.Telefono);
        ValidateChange("Contacto", "EmailPrincipal", contrato.EmailPrincipal, dto.EmailPrincipal);
        ValidateChange("Contacto", "PersonaContacto", contrato.PersonaContacto, dto.PersonaContacto);
        ValidateChange("Contacto", "EmailAdministrador", contrato.EmailAdministrador, dto.EmailAdministrador);
        ValidateChange("Datos Fiscales y Bancarios", "Cuit", contrato.Cuit, dto.Cuit);
        ValidateChange("Datos Fiscales y Bancarios", "CondicionIvaId", contrato.CondicionIvaId.ToString(), dto.CondicionIvaId.ToString());
        ValidateChange("Datos Fiscales y Bancarios", "Cbu", contrato.Cbu, dto.Cbu);
        ValidateChange("Datos Fiscales y Bancarios", "DomicilioPuntoPago", contrato.DomicilioPuntoPago, dto.DomicilioPuntoPago);
        ValidateChange("Representación", "UsuarioRepresentanteId", contrato.UsuarioRepresentanteId.ToString(), dto.UsuarioRepresentanteId.ToString());

        // 2. Aplicar nuevos valores
        contrato.Denominacion = dto.Denominacion.Trim();
        contrato.Domicilio = dto.Domicilio.Trim();
        contrato.Telefono = dto.Telefono.Trim();
        contrato.EmailPrincipal = dto.EmailPrincipal.Trim();
        contrato.PersonaContacto = dto.PersonaContacto.Trim();
        contrato.EmailAdministrador = dto.EmailAdministrador.Trim();
        contrato.Cuit = dto.Cuit.Trim();
        contrato.Cbu = dto.Cbu.Trim();
        contrato.DomicilioPuntoPago = dto.DomicilioPuntoPago.Trim();
        contrato.CiudadId = dto.CiudadId;
        contrato.CondicionIvaId = dto.CondicionIvaId;
        contrato.UsuarioRepresentanteId = dto.UsuarioRepresentanteId;

        if (cambios.Count > 0)
        {
            await _context.HistorialCambiosContratos.AddRangeAsync(cambios);
        }

        await _context.SaveChangesAsync();

        return await GetByIdAsync(contrato.Id);
    }
    
    public async Task<IEnumerable<HistorialContratoDto>> GetHistoricalAsync(int contratoId)
    {
        return await _context.HistorialCambiosContratos
            .AsNoTracking()
            .Where(h => h.ContratoId == contratoId)
            .Include(h => h.Usuario)
            .OrderByDescending(h => h.FechaCambio)
            .Select(h => new HistorialContratoDto
            {
                Id = h.Id,
                Seccion = h.Seccion,
                Campo = h.Campo,
                ValorPrevio = h.ValorPrevio,
                FechaCambio = h.FechaCambio,
                UsuarioId = h.UsuarioId,
                UsuarioNombre = $"{h.Usuario.Nombre} {h.Usuario.Apellido}".Trim()
            })
            .ToListAsync();
    }
}