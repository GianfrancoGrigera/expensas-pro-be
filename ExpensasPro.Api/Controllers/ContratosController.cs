using ExpensasPro.Api.DTOs.Contratos;
using ExpensasPro.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpensasPro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ContratosController : ControllerBase
{
    private readonly IContratoService _contratoService;

    public ContratosController(IContratoService contratoService)
    {
        _contratoService = contratoService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ContratoResponseDto>>> GetAll()
    {
        var contratos = await _contratoService.GetAllAsync();
        return Ok(contratos);
    }
    
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ContratoResponseDto>> GetById(int id)
    {
        var contrato = await _contratoService.GetByIdAsync(id);
        if (contrato is null)
            return NotFound(new { message = $"No se encontró el contrato con ID {id}." });

        return Ok(contrato);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ContratoResponseDto>> Create([FromBody] CreateContratoDto dto)
    {
        try
        {
            var creado = await _contratoService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Representante")]
    public async Task<ActionResult<ContratoResponseDto>> Update(int id, [FromBody] UpdateContratoDto dto)
    {
        try
        {
            var actualizado = await _contratoService.UpdateAsync(id, dto);
            if (actualizado is null)
                return NotFound(new { message = $"No se encontró el contrato con ID {id}." });

            return Ok(actualizado);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [HttpGet("{id:int}/historial")]
    public async Task<ActionResult<IEnumerable<HistorialContratoDto>>> GetHistorial(int id)
    {
        var historial = await _contratoService.GetHistoricalAsync(id);
        return Ok(historial);
    }
}