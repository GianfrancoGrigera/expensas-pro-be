using ExpensasPro.Api.Data;
using ExpensasPro.Api.DTOs.ArchivosPublicacion;
using ExpensasPro.Api.DTOs.Expensas;
using ExpensasPro.Api.Entities;
using ExpensasPro.Api.Extensions;
using ExpensasPro.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExpensasPro.Api.Services;

public class PublicacionService : IPublicacionService
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public PublicacionService(AppDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }
    
    public async Task<IEnumerable<ArchivoPublicacionResponseDto>> GetArchivosPublicacionAsync()
    {
        var query = _context.ArchivosPublicacion
            .AsNoTracking()
            .Include(a => a.Usuario)
            .Include(a => a.Expensas)
            .AsQueryable();

        return await query
            .OrderByDescending(a => a.FechaProcesamiento)
            .Select(a => new ArchivoPublicacionResponseDto
            {
                Id = a.Id,
                Nombre = a.Nombre,
                FechaProcesamiento = a.FechaProcesamiento,
                UsuarioAdministrativoId = a.UsuarioAdministrativoId,
                UsuarioAdministrativoNombre = $"{a.Usuario.Nombre} {a.Usuario.Apellido}".Trim(),
                CantidadExpensas = a.Expensas.Count,
                MontoTotalPrimerVencimiento = a.Expensas.Sum(e => e.ImportePrimerVencimiento)
            })
            .ToListAsync();
    }

    public async Task<ArchivoPublicacionResponseDto?> GetArchivoPublicacionByIdAsync(int id)
    {
        var archivo = await _context.ArchivosPublicacion
            .AsNoTracking()
            .Include(a => a.Usuario)
            .Include(a => a.Expensas)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (archivo is null) return null;

        return new ArchivoPublicacionResponseDto
        {
            Id = archivo.Id,
            Nombre = archivo.Nombre,
            FechaProcesamiento = archivo.FechaProcesamiento,
            UsuarioAdministrativoId = archivo.UsuarioAdministrativoId,
            UsuarioAdministrativoNombre = $"{archivo.Usuario.Nombre} {archivo.Usuario.Apellido}".Trim(),
            CantidadExpensas = archivo.Expensas.Count,
            MontoTotalPrimerVencimiento = archivo.Expensas.Sum(e => e.ImportePrimerVencimiento)
        };
    }

    public async Task<ArchivoPublicacionResponseDto> ProcessArchivoAsync(CreateArchivoPublicacionDto dto)
    {
        var usuarioId = _currentUser.UsuarioId
                        ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");

        // Validar permisos por contrato si no es Admin
        if (!_currentUser.IsAdmin)
        {
            throw new UnauthorizedAccessException("Solo puedes publicar expensas correspondientes a tu contrato.");
        }
        
        // Cargar en memoria los consorcios únicos referenciados para validar existencia y relación con Contrato
        var consorcioIds = dto.Expensas.Select(e => e.ConsorcioId).Distinct().ToList();
        var consorciosMap = await _context.Consorcios
            .AsNoTracking()
            .Include(c => c.Pedido)
            .Where(c => consorcioIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, c => c.Pedido.ContratoId);

        foreach (var item in dto.Expensas)
        {
            if (!consorciosMap.TryGetValue(item.ConsorcioId, out var contratoRealDelConsorcio))
                throw new ArgumentException($"El consorcio con ID {item.ConsorcioId} no existe.");

            if (contratoRealDelConsorcio != item.ContratoId)
                throw new ArgumentException($"El consorcio {item.ConsorcioId} no pertenece al contrato {item.ContratoId}.");
        }

        var ahora = DateTime.Now;
        
        var archivo = new ArchivoPublicacion
        {
            Nombre = dto.Nombre.Trim(),
            UsuarioAdministrativoId = usuarioId,
            FechaProcesamiento = ahora,
            Expensas = dto.Expensas.Select(item => new Expensa
            {
                ConsorcioId = item.ConsorcioId,
                ContratoId = item.ContratoId,
                FechaCreacion = ahora,
                FechaActualizacion = ahora,
                CodigoUnidadFuncional = item.CodigoUnidadFuncional,
                Periodo = item.Periodo.Trim(),
                NombreUsuarioFinal = item.NombreUsuarioFinal?.Trim(),
                EmailUsuarioFinal = item.EmailUsuarioFinal.Trim(),
                Ubicacion = item.Ubicacion?.Trim(),
                FechaPrimerVencimiento = item.FechaPrimerVencimiento,
                ImportePrimerVencimiento = item.ImportePrimerVencimiento,
                FechaSegundoVencimiento = item.FechaSegundoVencimiento,
                ImporteSegundoVencimiento = item.ImporteSegundoVencimiento,
                CodigoPago = item.CodigoPago.Trim()
            }).ToList()
        };

        await _context.ArchivosPublicacion.AddAsync(archivo);
        await _context.SaveChangesAsync();

        return (await GetArchivoPublicacionByIdAsync(archivo.Id))!;
    }

    public async Task<bool> DeleteArchivoPublicacionAsync(int id)
    {
        var archivo = await _context.ArchivosPublicacion.FirstOrDefaultAsync(a => a.Id == id);
        if (archivo is null) return false;

        // Como configuraste DeleteBehavior.Cascade en AppDbContext, elimina el archivo y sus expensas asociadas
        _context.ArchivosPublicacion.Remove(archivo);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<ExpensaResponseDto>> GetExpensasAsync(int? contratoId = null, int? consorcioId = null, int? archivoId = null, string? periodo = null)
    {
        var query = _context.Expensas
            .AsNoTracking()
            .Include(e => e.ArchivoPublicacion)
            .Include(e => e.Contrato)
            .Include(e => e.Consorcio)
            .AsQueryable();

        if (contratoId.HasValue)
        {
            query = query.Where(e => e.ContratoId == contratoId.Value);
        }

        if (consorcioId.HasValue)
            query = query.Where(e => e.ConsorcioId == consorcioId.Value);

        if (archivoId.HasValue)
            query = query.Where(e => e.ArchivoPublicacionId == archivoId.Value);

        if (!string.IsNullOrWhiteSpace(periodo))
            query = query.Where(e => e.Periodo == periodo.Trim());

        return await query
            .OrderByDescending(e => e.FechaPrimerVencimiento)
            .ThenBy(e => e.CodigoUnidadFuncional)
            .Select(e => e.MapToDto())
            .ToListAsync();
    }

    public async Task<ExpensaResponseDto?> GetExpensasByIdAsync(int id)
    {
        var expensa = await _context.Expensas
            .AsNoTracking()
            .Include(e => e.ArchivoPublicacion)
            .Include(e => e.Contrato)
            .Include(e => e.Consorcio)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (expensa is null) return null;

        return expensa.MapToDto();
    }

    public async Task<ExpensaResponseDto?> GetExpensasByCodigoPagoAsync(string codigoPago)
    {
        var codigoNormalizado = codigoPago.Trim();

        var expensa = await _context.Expensas
            .AsNoTracking()
            .Include(e => e.ArchivoPublicacion)
            .Include(e => e.Contrato)
            .Include(e => e.Consorcio)
            .FirstOrDefaultAsync(e => e.CodigoPago == codigoNormalizado);

        return expensa is null ? null : expensa.MapToDto();
    }
}