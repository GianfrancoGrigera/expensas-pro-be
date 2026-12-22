using ExpensasPro.Services.DTOs.Reportes;
using ExpensasPro.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpensasPro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Administrativo")]
public class ReportesController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportesController(IReportService reportService)
    {
        _reportService = reportService;
    }
    
    [HttpGet("deuda-procesada")]
    public async Task<ActionResult<List<DeudaProcesadaItemDto>>> GetDeudaProcesada(
        [FromQuery] DeudaProcesadaFilterDto filtro)
    {
        var resultado = await _reportService.GetDeudaProcesadosAsync(filtro);

        return Ok(resultado.ToList());
    }
}