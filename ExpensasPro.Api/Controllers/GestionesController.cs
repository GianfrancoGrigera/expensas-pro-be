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
    public async Task<ActionResult<IEnumerable<GestionResponseDto>>> GetAll(
        [FromQuery] int? contratoId,
        [FromQuery] GestionEstado? estado)
    {
        var gestiones = await _gestionService.GetAllAsync(contratoId, estado);
        return Ok(gestiones);
    }
    
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GestionResponseDto>> GetById(int id)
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
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [HttpPut("{id:int}")]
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
        catch (ArgumentException ex)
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
}