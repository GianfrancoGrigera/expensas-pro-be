namespace ExpensasPro.Services.DTOs.Reportes;

public class DeudaProcesadaFilterDto
{
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }
    public string? Estado { get; set; }
    public string? CodigoContrato { get; set; }
    public int? CodigoConsorcio { get; set; }
}