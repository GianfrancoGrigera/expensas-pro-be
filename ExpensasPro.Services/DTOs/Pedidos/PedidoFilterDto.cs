using ExpensasPro.Data.Enums;

namespace ExpensasPro.Services.DTOs.Pedidos;

public class PedidoFilterDto
{
    public int? PedidoId { get; set; }
    public string? Contrato { get; set; }
    public PedidoEstado? Estado { get; set; }
}