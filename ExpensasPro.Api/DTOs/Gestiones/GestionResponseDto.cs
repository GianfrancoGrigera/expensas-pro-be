using ExpensasPro.Api.Enums;

namespace ExpensasPro.Api.DTOs.Gestiones;

public class GestionResponseDto
{
    public int Id { get; set; }
    public int ContratoId { get; set; }
    public string ContratoDenominacion { get; set; } = string.Empty;

    public int UsuarioReponsableId { get; set; }
    public string UsuarioResponsableNombre { get; set; } = string.Empty;

    public GestionEstado Estado { get; set; }
    public string EstadoDescripcion { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }
    public DateTime FechaActualizacion { get; set; }
    public DateTime? FechaProgramada { get; set; }

    public int TipoGestion { get; set; }
    public int TipoAsunto { get; set; }
}