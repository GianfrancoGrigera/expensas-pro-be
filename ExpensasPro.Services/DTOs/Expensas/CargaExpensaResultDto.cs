namespace ExpensasPro.Services.DTOs.Expensas;

public class CargaExpensaResultDto
{
    public bool Exito { get; set; }
    public int? CargaExpensaId { get; set; }
    public int CantidadProcesada { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public List<string> Errores { get; set; } = new();
}