namespace ExpensasPro.Services.DTOs.Reportes;

public class DeudaProcesadaItemDto
{
    public int CargaExpensaId { get; set; }
    public DateTime FechaProcesamiento { get; set; }
    public int CodigoContrato { get; set; }
    public int CodigoConsorcio { get; set; }
    public decimal TotalDeuda { get; set; }
    public int RegistrosProcesados { get; set; }
    public DateTime FechaVigencia { get; set; }
    public string Estado { get; set; } = string.Empty;
    public bool EstaVencida { get; set; }
}