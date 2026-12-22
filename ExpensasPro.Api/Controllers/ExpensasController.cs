using ExpensasPro.Services.DTOs.Expensas;
using ExpensasPro.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpensasPro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExpensasController : ControllerBase
{
    private readonly IPublicacionService _publicacionService;

    public ExpensasController(IPublicacionService publicacionService)
    {
        _publicacionService = publicacionService;
    }
    
    [HttpGet("deuda-procesada")]
    [Authorize(Roles = "Admin,Administrativo")]
    public async Task<ActionResult<IEnumerable<ReporteDeudaProcesadaDto>>> GetReporteDeudaProcesada(
        [FromQuery] ReporteDeudaProcesadaFilterDto filter)
    {
        var reporte = await _publicacionService.GetProcessedExpensasAsync(filter);
        return Ok(reporte);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReporteDeudaProcesadaDto>>> GetAll(
        [FromQuery] int? contratoId,
        [FromQuery] int? consorcioId,
        [FromQuery] int? archivoId,
        [FromQuery] string? periodo)
    {
        var expensas = await _publicacionService.GetExpensasAsync(contratoId, consorcioId, archivoId, periodo);
        return Ok(expensas);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReporteDeudaProcesadaDto>> GetById(int id)
    {
        try
        {
            var expensa = await _publicacionService.GetExpensasByIdAsync(id);
            if (expensa is null)
                return NotFound(new { message = $"No se encontró la expensa con ID {id}." });

            return Ok(expensa);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
    
    // Endpoint público útil para un portal de pago de propietarios usando el código de 16 caracteres
    [HttpGet("codigo-pago/{codigoPago}")]
    [AllowAnonymous]
    public async Task<ActionResult<ReporteDeudaProcesadaDto>> GetByCodigoPago(string codigoPago)
    {
        var expensa = await _publicacionService.GetExpensasByCodigoPagoAsync(codigoPago);
        if (expensa is null)
            return NotFound(new { message = "No se encontró ninguna expensa para el código de pago ingresado." });

        return Ok(expensa);
    }
}