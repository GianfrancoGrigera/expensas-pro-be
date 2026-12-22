namespace ExpensasPro.Services.DTOs.Pedidos;

public class HistorialPedidoDto
{
    public int Id { get; set; }
    public DateTime FechaCambio { get; set; }
    public int UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = string.Empty;
    public string CodigoConsorcio { get; set; } = string.Empty;
    public string PropiedadCambio { get; set; } = string.Empty;
    public string? ValorPrevio { get; set; }
}