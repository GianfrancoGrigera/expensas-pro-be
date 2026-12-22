namespace ExpensasPro.Services.DTOs.Expensas;

public class ReporteDeudaProcesadaFilterDto
{
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }
    public string? Estado { get; set; }
    public string? CodigoContrato { get; set; }
    public string? CodigoConsorcio { get; set; }
}