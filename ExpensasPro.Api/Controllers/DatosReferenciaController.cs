using ExpensasPro.Api.Data;
using ExpensasPro.Api.DTOs.DatosReferencia;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpensasPro.Api.Controllers;

[ApiController]
[Route("api/datos-referencia")]
[Authorize]
public class DatosReferenciaController : ControllerBase
{
    private readonly AppDbContext _context;

    public DatosReferenciaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("provincias")]
    public async Task<ActionResult<IEnumerable<ProvinciaDto>>> GetProvincias()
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

        return Ok(provincias);
    }
    
    [HttpGet("provincias/{provinciaId:int}/ciudades")]
    public async Task<ActionResult<IEnumerable<CiudadDto>>> GetCiudadesPorProvincia(int provinciaId)
    {
        var existeProvincia = await _context.Provincias.AnyAsync(p => p.Id == provinciaId);
        if (!existeProvincia)
            return NotFound(new { message = $"No se encontró la provincia con ID {provinciaId}." });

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

        return Ok(ciudades);
    }
    
    [HttpGet("condiciones-iva")]
    public async Task<ActionResult<IEnumerable<CondicionIvaDto>>> GetCondicionesIva()
    {
        var condiciones = await _context.CondicionesIva
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .Select(c => new CondicionIvaDto
            {
                Id = c.Id,
                Descripcion = c.Descripcion
            })
            .ToListAsync();

        return Ok(condiciones);
    }
}