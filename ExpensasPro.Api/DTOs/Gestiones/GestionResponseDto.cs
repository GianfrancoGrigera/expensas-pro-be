using ExpensasPro.Api.Enums;

namespace ExpensasPro.Api.DTOs.Gestiones;

public class GestionResponseDto
{
    public int Id { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaActualizacion { get; set; }
    public int ContratoId { get; set; }
    public string ContratoCodigo { get; set; } = String.Empty;
    public string ContratoDenominacion { get; set; } = string.Empty;
    public int TipoGestion { get; set; }
    public int TipoAsunto { get; set; }
    public string DetalleInicial { get; set; } = String.Empty;
    public GestionEstado Estado { get; set; }
    public int UsuarioReponsableId { get; set; }
    public string UsuarioResponsableNombre { get; set; } = string.Empty;
}