using ExpensasPro.Api.Enums;

namespace ExpensasPro.Api.Entities;

public class Pedido
{
    public int Id { get; set; }
    public int ContratoId { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaAprobacion { get; set; }
    public PedidoEstado Estado { get; set; }
    
    public Contrato Contrato { get; set; }
    public ICollection<Consorcio> Consorcios { get; set; } = new List<Consorcio>();
    public ICollection<HistorialCambiosPedido> HistorialCambios { get; set; }
}