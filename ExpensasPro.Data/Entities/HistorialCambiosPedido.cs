namespace ExpensasPro.Data.Entities;

public class HistorialCambiosPedido
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public int UsuarioId { get; set; }
    public DateTime FechaCambio { get; set; }
    public int? CodigoConsorcio { get; set; }
    public string PropiedadCambio { get; set; } = string.Empty;
    public string ValorPrevio { get; set; } = string.Empty;
    
    public Pedido Pedido { get; set; }
    public Usuario Usuario { get; set; }
}