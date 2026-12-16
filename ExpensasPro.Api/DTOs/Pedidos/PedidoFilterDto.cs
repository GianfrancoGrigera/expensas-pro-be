using ExpensasPro.Api.Enums;

namespace ExpensasPro.Api.DTOs.Pedidos;

public class PedidoFilterDto
{
    public int? PedidoId { get; set; }
    public string? CodigoContrato { get; set; }
    public PedidoEstado? Estado { get; set; }
    public int? ContratoId { get; set; }
}