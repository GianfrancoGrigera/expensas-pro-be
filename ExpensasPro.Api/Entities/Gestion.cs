using ExpensasPro.Api.Enums;

namespace ExpensasPro.Api.Entities;

public class Gestion
{
    public int Id { get; set; }
    public int ContratoId { get; set; }
    public int UsuarioReponsableId { get; set; }
    public GestionEstado Estado { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaActualizacion { get; set; }
    public DateTime? FechaProgramada { get; set; }
    public int TipoGestion { get; set; }
    public int TipoAsunto { get; set; }
    
    public Contrato Contrato { get; set; }
    public Usuario Usuario { get; set; }
    public ICollection<HistorialCambiosGestion> HistorialCambios { get; set; }
}