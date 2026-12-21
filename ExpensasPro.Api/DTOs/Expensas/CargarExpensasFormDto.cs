namespace ExpensasPro.Api.DTOs.Expensas;

public class CargarExpensasFormDto
{
    public IFormFile Archivo { get; set; } = null!;
    public bool EsConvenioCuotas { get; set; }
}