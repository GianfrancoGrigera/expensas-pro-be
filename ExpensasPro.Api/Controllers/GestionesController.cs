using ExpensasPro.Api.DTOs.Gestiones;
using ExpensasPro.Api.Enums;
using ExpensasPro.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpensasPro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GestionesController : ControllerBase
{
    private readonly IGestionService _gestionService;

    public GestionesController(IGestionService gestionService)
    {
        _gestionService = gestionService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Representante,Administrativo")]
    public async Task<ActionResult<IEnumerable<GestionResponseDto>>> GetAll([FromQuery] GestionFilterDto filter)
    {
        var gestiones = await _gestionService.GetAllAsync(filter);
        return Ok(gestiones);
    }
    
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Representante,Administrativo")]
    public async Task<ActionResult<GestionDetailResponseDto>> GetById(int id)
    {
        try
        {
            var gestion = await _gestionService.GetByIdAsync(id);
            if (gestion is null)
                return NotFound(new { message = $"No se encontró la gestión con ID {id}." });

            return Ok(gestion);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Representante,Administrativo")]
    public async Task<ActionResult<GestionResponseDto>> Create([FromBody] CreateGestionDto dto)
    {
        try
        {
            var creada = await _gestionService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creada.Id }, creada);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Representante,Administrativo")]
    public async Task<ActionResult<GestionResponseDto>> Update(int id, [FromBody] UpdateGestionDto dto)
    {
        try
        {
            var actualizada = await _gestionService.UpdateAsync(id, dto);
            if (actualizada is null)
                return NotFound(new { message = $"No se encontró la gestión con ID {id}." });

            return Ok(actualizada);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id:int}/comentarios")]
    public async Task<ActionResult<HistorialGestionDto>> AgregarComentario(
        int id,
        [FromBody] AddCommentGestionDto dto)
    {
        try
        {
            var entrada = await _gestionService.AddCommentAsync(id, dto);
            if (entrada is null)
                return NotFound(new { message = $"No se encontró la gestión con ID {id}." });

            return Ok(entrada);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
    
    [HttpGet("{id:int}/historial")]
    public async Task<ActionResult<IEnumerable<HistorialGestionDto>>> GetHistorial(int id)
    {
        try
        {
            var historial = await _gestionService.GetHistoricalAsync(id);
            return Ok(historial);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (ArgumentException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
    
    [HttpPost("{id:int}/notificar-responsable")]
    [Authorize(Roles = "Admin,Representante,Administrativo")]
    public async Task<IActionResult> NotificarResponsable(int id)
    {
        try
        {
            var notificado = await _gestionService.NotofyResponsibleAsync(id);
            if (!notificado)
                return NotFound(new { message = $"No se encontró la gestión con ID {id}." });

            return Ok(new { message = "Notificación enviada por email y sistema interno al responsable asignado." });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [HttpPatch("{id:int}/reabrir")]
    [Authorize(Roles = "Admin,Representante,Administrativo")]
    public async Task<ActionResult<GestionDetailResponseDto>> Reabrir(int id)
    {
        try
        {
            var reabierta = await _gestionService.ReopenAsync(id);
            if (reabierta is null)
                return NotFound(new { message = $"No se encontró la gestión con ID {id}." });

            return Ok(reabierta);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}