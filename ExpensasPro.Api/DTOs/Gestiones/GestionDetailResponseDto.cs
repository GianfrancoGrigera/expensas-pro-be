namespace ExpensasPro.Api.DTOs.Gestiones;

public class GestionDetailResponseDto : GestionResponseDto
{
    public DateTime? FechaProgramada { get; set; }
    public bool EsResponsableActual { get; set; }
    public bool EsEditable { get; set; }
    public bool PuedeReabrir { get; set; }
    public List<HistorialGestionDto> HistorialCambios { get; set; } = new();
}