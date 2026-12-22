namespace ExpensasPro.Services.DTOs.Contratos;

public class HistorialContratoDto
{
    public int Id { get; set; }
    public string Seccion { get; set; } = string.Empty;
    public string Campo { get; set; } = string.Empty;
    public string? ValorPrevio { get; set; }
    public DateTime FechaCambio { get; set; }
    public int UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = string.Empty;
}