namespace ExpensasPro.Data.Entities;

public class HistorialCambiosContrato
{
    public int Id { get; set; }
    public int ContratoId { get; set; }
    public int UsuarioId { get; set; }
    public DateTime FechaCambio { get; set; }
    public string? Seccion { get; set; }
    public string Campo { get; set; } = string.Empty;
    public string ValorPrevio { get; set; } = string.Empty;
    
    public Contrato Contrato { get; set; }
    public Usuario Usuario { get; set; }
}