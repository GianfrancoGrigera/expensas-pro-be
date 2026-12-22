using ExpensasPro.Data.Data;
using ExpensasPro.Data.Entities;
using ExpensasPro.Services.DTOs.DatosReferencia;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpensasPro.Api.Controllers;

[ApiController]
[Route("api/datos-referencia")]
[Authorize]
public class DatosReferenciaController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly UserManager<Usuario> _userManager;

    public DatosReferenciaController(AppDbContext context, UserManager<Usuario> userManager)
    {
        _context = context;
        _userManager = userManager;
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
    
    [HttpGet("representantes")]
    public async Task<ActionResult<IEnumerable<UsuariosRepresentantesDto>>> GetUsuariosRepresentantes()
    {
        var usuarios = await _userManager.GetUsersInRoleAsync("Representante");

        var result = usuarios
            .Where(u => u.Activo)
            .OrderBy(u => u.Nombre)
            .ThenBy(u => u.Apellido)
            .Select(u => new UsuariosRepresentantesDto
            {
                Id = u.Id,
                Nombre = $"{u.Nombre} {u.Apellido}",
            })
            .ToList();

        return Ok(result);
    }
}