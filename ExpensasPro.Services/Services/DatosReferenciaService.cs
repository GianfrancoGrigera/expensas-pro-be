using ExpensasPro.Data.Data;
using ExpensasPro.Services.DTOs.DatosReferencia;
using ExpensasPro.Services.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExpensasPro.Services.Services;

public class DatosReferenciaService : IDatosReferenciaService
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public DatosReferenciaService(AppDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<List<ProvinciaDto>> GetAllProvinciasAsync()
    {
        var provincias = await _context.Provincias
            .AsNoTracking()
            .OrderBy(p => p.Nombre)
            .Select(p => new ProvinciaDto
            {
                Id = p.Id,
                Nombre = p.Nombre
            })
            .ToListAsync();

        return provincias;
    }

    public async Task<List<CiudadDto>> GetCiudadesByPronviciaIdAsync(int provinciaId)
    {
        var existeProvincia = await _context.Provincias.AnyAsync(p => p.Id == provinciaId);
        if (!existeProvincia)
            throw new ArgumentException($"No se encontró la provincia con ID {provinciaId}.");

        var ciudades = await _context.Ciudades
            .AsNoTracking()
            .Where(c => c.ProvinciaId == provinciaId)
            .OrderBy(c => c.Nombre)
            .Select(c => new CiudadDto
            {
                Id = c.Id,
                Nombre = c.Nombre,
                CodigoPostal = c.CodigoPostal,
                ProvinciaId = c.ProvinciaId
            })
            .ToListAsync();
        
        return ciudades;
    }

    public async Task<List<CondicionIvaDto>> GetCondicionesIvaAsync()
    {
        var condicionesIva = await _context.CondicionesIva
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .Select(c => new CondicionIvaDto
            {
                Id = c.Id,
                Descripcion = c.Descripcion
            })
            .ToListAsync();
        
        return condicionesIva;
    }
}