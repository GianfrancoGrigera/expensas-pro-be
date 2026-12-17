namespace ExpensasPro.Api.DTOs.Expensas;

public class ReporteDeudaProcesadaDto
{
    public int ArchivoPublicacionId { get; set; }
    public DateTime FechaProcesamiento { get; set; }
    public int ContratoId { get; set; }
    public string CodigoContrato { get; set; } = string.Empty;
    public string ContratoDenominacion { get; set; } = string.Empty;
    public int ConsorcioId { get; set; }
    public int CodigoConsorcio { get; set; }
    public string ConsorcioDenominacion { get; set; } = string.Empty;
    public decimal TotalDeuda { get; set; }
    public int RegistrosProcesados { get; set; }
    public DateTime FechaVigencia { get; set; }
    public bool EstaVencida { get; set; }
    public string EstadoVigencia => EstaVencida ? "Vencida" : "Vigente";
}