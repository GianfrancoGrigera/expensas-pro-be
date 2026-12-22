using ExpensasPro.Services.DTOs.Consorcios;
using ExpensasPro.Services.DTOs.Expensas;
using ExpensasPro.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpensasPro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ConsorciosController : ControllerBase
{
    private readonly IConsorcioService _consorcioService;
    private readonly ICargaExpensasService _cargaExpensasService;

    public ConsorciosController(IConsorcioService consorcioService, ICargaExpensasService cargaExpensasService)
    {
        _consorcioService = consorcioService;
        _cargaExpensasService = cargaExpensasService;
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
    
    [HttpPost("{consorcioId:int}/cargar")]
    [RequestSizeLimit(10_000_000)]
    [Consumes("multipart/form-data")]
    [Authorize(Roles = "Admin,Administrativo")]
    public async Task<IActionResult> Cargar(
        int consorcioId,
        [FromForm] CargarExpensasFormDto form)
    {
        var result = await _cargaExpensasService.ProcesarAsync(consorcioId, form.Archivo,
            form.EsConvenioCuotas);
        return result.Exito ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{archivoPublicacionId:int}/enviar-boletas")]
    public async Task<IActionResult> EnviarBoletas(int archivoPublicacionId)
    {
        try
        {
            await _cargaExpensasService.EnviarBoletasAsync(archivoPublicacionId);
            return Ok(new { message = "Boletas enviadas correctamente a los propietarios." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}