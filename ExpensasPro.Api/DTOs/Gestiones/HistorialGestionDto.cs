namespace ExpensasPro.Api.DTOs.Gestiones;

public class HistorialGestionDto
{
    public int Id { get; set; }
    public DateTime FechaCambio { get; set; }
    public string Comentario { get; set; } = string.Empty;
    public int UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = string.Empty;
}