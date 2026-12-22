using ExpensasPro.Services.DTOs.ArchivosPublicacion;
using ExpensasPro.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpensasPro.Api.Controllers;

[ApiController]
[Route("api/archivos-publicacion")]
[Authorize]
public class ArchivosPublicacionController : ControllerBase
{
    private readonly IPublicacionService _publicacionService;

    public ArchivosPublicacionController(IPublicacionService publicacionService)
    {
        _publicacionService = publicacionService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ArchivoPublicacionResponseDto>>> GetAll()
    {
        var archivos = await _publicacionService.GetArchivosPublicacionAsync();
        return Ok(archivos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ArchivoPublicacionResponseDto>> GetById(int id)
    {
        try
        {
            var archivo = await _publicacionService.GetArchivoPublicacionByIdAsync(id);
            if (archivo is null)
                return NotFound(new { message = $"No se encontró el archivo de publicación con ID {id}." });

            return Ok(archivo);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
    
    [HttpPost]
    public async Task<ActionResult<ArchivoPublicacionResponseDto>> Create([FromBody] CreateArchivoPublicacionDto dto)
    {
        try
        {
            var creado = await _publicacionService.ProcessArchivoAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var eliminado = await _publicacionService.DeleteArchivoPublicacionAsync(id);
        if (!eliminado)
            return NotFound(new { message = $"No se encontró el archivo de publicación con ID {id}." });

        return NoContent();
    }
}