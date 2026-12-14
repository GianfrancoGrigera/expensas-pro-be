namespace ExpensasPro.Api.Entities;

public class HistorialCambiosGestion
{
    public int Id { get; set; }
    public int GestionId { get; set; }
    public int UsuarioId { get; set; }
    public DateTime FechaCambio { get; set; }
    public string Comentario { get; set; }
    
    public Gestion Gestion { get; set; }
    public Usuario Usuario { get; set; }
}