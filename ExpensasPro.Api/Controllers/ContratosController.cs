using ExpensasPro.Services.DTOs.Contratos;
using ExpensasPro.Services.Services.Interfaces;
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
    [Authorize(Roles = "Admin,Representante,Administrativo")]
    public async Task<ActionResult<IEnumerable<ContratoResponseDto>>> GetAll([FromQuery] ContratoFilterDto filter)
    {
        var contratos = await _contratoService.GetAllAsync(filter);
        return Ok(contratos);
    }
    
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Representante,Administrativo")]
    public async Task<ActionResult<ContratoResponseDto>> GetById(int id)
    {
        try
        {
            var contrato = await _contratoService.GetByIdAsync(id);
            if (contrato is null)
                return NotFound(new { message = $"No se encontró el contrato con ID {id}." });

            return Ok(contrato);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Representante")]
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
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [HttpGet("{id:int}/historial")]
    [Authorize(Roles = "Admin,Representante,Administrativo")]
    public async Task<ActionResult<IEnumerable<HistorialContratoDto>>> GetHistorial(int id)
    {
        try
        {
            var historial = await _contratoService.GetHistoricalAsync(id);
            return Ok(historial);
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
    
    [HttpGet("validar-codigo/{codigo}")]
    [Authorize(Roles = "Admin,Representante")]
    public async Task<ActionResult<bool>> ValidarCodigo(int codigo)
    {
        var existe = await _contratoService.ValidateCodigoAsync(codigo);
        return Ok(new { existe });
    }
    
    [HttpPatch("{id:int}/desactivar")]
    [Authorize(Roles = "Admin,Representante")]
    public async Task<IActionResult> Desactivar(int id)
    {
        try
        {
            var desactivado = await _contratoService.DeactivateAsync(id);
            if (!desactivado)
                return NotFound(new { message = $"No se encontró el contrato con ID {id}." });

            return Ok(new { message = "Contrato desactivado correctamente." });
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
    
    [HttpPatch("{id:int}/activar")]
    [Authorize(Roles = "Admin,Representante")]
    public async Task<IActionResult> Activar(int id)
    {
        try
        {
            var activado = await _contratoService.ActivateAsync(id);
            if (!activado)
                return NotFound(new { message = $"No se encontró el contrato con ID {id}." });

            return Ok(new { message = "Contrato activado correctamente." });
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