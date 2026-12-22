using ExpensasPro.Services.DTOs.Pedidos;
using ExpensasPro.Services.Services;
using ExpensasPro.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpensasPro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _pedidoService;

    public PedidosController(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Representante,Administrativo")]
    public async Task<ActionResult<IEnumerable<PedidoResponseDto>>> GetAll([FromQuery] PedidoFilterDto filter)
    {
        var pedidos = await _pedidoService.GetAllAsync(filter);
        return Ok(pedidos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PedidoResponseDto>> GetById(int id)
    {
        try
        {
            var pedido = await _pedidoService.GetByIdAsync(id);
            if (pedido is null)
                return NotFound(new { message = $"No se encontró el pedido con ID {id}." });

            return Ok(pedido);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
    
    [HttpPost]
    public async Task<ActionResult<PedidoResponseDto>> Create([FromBody] CreatePedidoDto dto)
    {
        try
        {
            var creado = await _pedidoService.CreateAsync(dto);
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
    
    [HttpGet("{id:int}/historial")]
    [Authorize(Roles = "Admin,Representante,Administrativo")]
    public async Task<ActionResult<IEnumerable<HistorialPedidoDto>>> GetHistorial(int id)
    {
        try
        {
            var historial = await _pedidoService.GetHistoricalsAsync(id);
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
    
    [HttpPatch("{id:int}/activar")]
    [Authorize(Roles = "Admin,Representante")]
    public async Task<IActionResult> Activar(int id)
    {
        try
        {
            var activado = await _pedidoService.ActivateAsync(id);
            if (!activado)
                return NotFound(new { message = $"No se encontró el pedido con ID {id}." });

            return Ok(new { message = "Pedido activado correctamente." });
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
    
    [HttpPatch("{id:int}/anular")]
    [Authorize(Roles = "Admin,Representante")]
    public async Task<IActionResult> Anular(int id)
    {
        try
        {
            var anulado = await _pedidoService.CancelAsync(id);
            if (!anulado)
                return NotFound(new { message = $"No se encontró el pedido con ID {id}." });

            return Ok(new { message = "Pedido anulado correctamente." });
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
    
    [HttpPost("{id:int}/duplicar")]
    [Authorize(Roles = "Admin,Representante")]
    public async Task<ActionResult<PedidoResponseDto>> Duplicar(
        int id,
        [FromQuery] bool confirmarConDeuda = false)
    {
        try
        {
            var duplicado = await _pedidoService.DuplicateAsync(id, confirmarConDeuda);
            if (duplicado is null)
                return NotFound(new { message = $"No se encontró el pedido con ID {id}." });

            return CreatedAtAction(nameof(GetById), new { id = duplicado.Id }, duplicado);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (PedidoService.DeudaVigenteConfirmationException ex)
        {
            return Conflict(new
            {
                requiresConfirmation = true,
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [HttpGet("{pedidoId:int}/exportar")]
    [Authorize(Roles = "Admin,Representante")]
    public async Task<IActionResult> ExportarConsorcios(
        int pedidoId,
        [FromQuery] string? search)
    {
        var contentFile = await _pedidoService.ExportConsorciosAsync(pedidoId, search);

        return File(
            contentFile,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"Consorcios_Pedido_{pedidoId}.xlsx");
    }
    
    [HttpGet("{pedidoId:int}/anexo")]
    [Authorize(Roles = "Admin,Representante,Administrativo")]
    public async Task<IActionResult> DescargarAnexo(int pedidoId)
    {
        try
        {
            var contentFile = await _pedidoService.GenerateAnexoAsync(pedidoId);

            return File(contentFile, "application/pdf", $"Anexo_Pedido_{pedidoId}.pdf");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}