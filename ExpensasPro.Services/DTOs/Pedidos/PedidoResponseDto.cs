using ExpensasPro.Data.Enums;

namespace ExpensasPro.Services.DTOs.Pedidos;

public class PedidoResponseDto
{
    public int Id { get; set; }
    public int ContratoId { get; set; }
    public int ContratoCodigo { get; set; }
    public string ContratoDenominacion { get; set; } = string.Empty;
    public PedidoEstado Estado { get; set; } = PedidoEstado.Pendiente;
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaAprobacion { get; set; }
    public int CantidadConsorcios { get; set; }
}