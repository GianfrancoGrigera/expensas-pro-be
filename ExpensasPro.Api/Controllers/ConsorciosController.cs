using ExpensasPro.Api.DTOs.Consorcios;
using ExpensasPro.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpensasPro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ConsorciosController : ControllerBase
{
    private readonly IConsorcioService _consorcioService;

    public ConsorciosController(IConsorcioService consorcioService)
    {
        _consorcioService = consorcioService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Representante,Administrativo")]
    public async Task<ActionResult<IEnumerable<ConsorcioResponseDto>>> GetAll([FromQuery] ConsorcioFilterDto filter)
    {
        try
        {
            var consorcios = await _consorcioService.GetAllAsync(filter);
            return Ok(consorcios);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
    
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Representante,Administrativo")]
    public async Task<ActionResult<ConsorcioResponseDto>> GetById(int id)
    {
        try
        {
            var consorcio = await _consorcioService.GetByIdAsync(id);
            if (consorcio is null)
                return NotFound(new { message = $"No se encontró el consorcio con ID {id}." });

            return Ok(consorcio);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Representante")]
    public async Task<ActionResult<ConsorcioResponseDto>> Create([FromBody] CreateConsorcioDto dto)
    {
        try
        {
            var creado = await _consorcioService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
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
    [Authorize(Roles = "Admin,Representante")]
    public async Task<ActionResult<ConsorcioResponseDto>> Update(int id, [FromBody] UpdateConsorcioDto dto)
    {
        try
        {
            var actualizado = await _consorcioService.UpdateAsync(id, dto);
            if (actualizado is null)
                return NotFound(new { message = $"No se encontró el consorcio con ID {id}." });

            return Ok(actualizado);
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
    
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Representante")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var eliminado = await _consorcioService.DeleteAsync(id);
            if (!eliminado)
                return NotFound(new { message = $"No se encontró el consorcio con ID {id}." });

            return Ok(new { message = "Consorcio eliminado correctamente." });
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
    
    // TODO: Descargar listado de Consorcios (Xlsx)
    // TODO: Cargar expensas a Consorcios
}