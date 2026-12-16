using ExpensasPro.Api.Enums;

namespace ExpensasPro.Api.DTOs.Pedidos;

public class PedidoResponseDto
{
    public int Id { get; set; }
    public int ContratoId { get; set; }
    public string ContratoCodigo { get; set; } = string.Empty;
    public string ContratoDenominacion { get; set; } = string.Empty;
    public PedidoEstado Estado { get; set; } = PedidoEstado.Pendiente;
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaAprobacion { get; set; }
    public int CantidadConsorcios { get; set; }
}