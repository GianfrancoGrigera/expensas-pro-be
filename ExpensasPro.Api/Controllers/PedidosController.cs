using ExpensasPro.Api.DTOs.Pedidos;
using ExpensasPro.Api.Services.Interfaces;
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
    public async Task<ActionResult<IEnumerable<PedidoResponseDto>>> GetAll([FromQuery] int? contratoId)
    {
        var pedidos = await _pedidoService.GetAllAsync(contratoId);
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
        catch (ArgumentException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}