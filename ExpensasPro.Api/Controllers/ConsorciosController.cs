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
    public async Task<ActionResult<IEnumerable<ConsorcioResponseDto>>> GetAll([FromQuery] int? pedidoId)
    {
        var consorcios = await _consorcioService.GetAllAsync(pedidoId);
        return Ok(consorcios);
    }
    
    [HttpGet("{id:int}")]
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
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [HttpPut("{id:int}")]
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
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}