using ExpensasPro.Api.Enums;

namespace ExpensasPro.Api.DTOs.Gestiones;

public class GestionFilterDto
{
    public string? CodigoGestion { get; set; }
    public string? CodigoContrato { get; set; }
    public GestionEstado? Estado { get; set; }
    public int? ResponsableId { get; set; }
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }
}