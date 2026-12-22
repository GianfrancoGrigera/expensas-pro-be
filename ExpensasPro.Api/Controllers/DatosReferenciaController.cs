using ExpensasPro.Data.Entities;
using ExpensasPro.Services.DTOs.DatosReferencia;
using ExpensasPro.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ExpensasPro.Api.Controllers;

[ApiController]
[Route("api/datos-referencia")]
[Authorize]
public class DatosReferenciaController : ControllerBase
{
    private readonly UserManager<Usuario> _userManager;
    private readonly IDatosReferenciaService _datosReferenciaService;

    public DatosReferenciaController(UserManager<Usuario> userManager, IDatosReferenciaService datosReferenciaService)
    {
        _userManager = userManager;
        _datosReferenciaService = datosReferenciaService;
    }

    [HttpGet("provincias")]
    public async Task<ActionResult<IEnumerable<ProvinciaDto>>> GetProvincias()
    {
        var provincias = await _datosReferenciaService.GetAllProvinciasAsync();
        
        return Ok(provincias);
    }
    
    [HttpGet("provincias/{provinciaId:int}/ciudades")]
    public async Task<ActionResult<IEnumerable<CiudadDto>>> GetCiudadesPorProvincia(int provinciaId)
    {
        try
        {
            var ciudades = await _datosReferenciaService.GetCiudadesByPronviciaIdAsync(provinciaId);
            return Ok(ciudades);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [HttpGet("condiciones-iva")]
    public async Task<ActionResult<IEnumerable<CondicionIvaDto>>> GetCondicionesIva()
    {
        var condicionesIva = await _datosReferenciaService.GetCondicionesIvaAsync();
        return Ok(condicionesIva);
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