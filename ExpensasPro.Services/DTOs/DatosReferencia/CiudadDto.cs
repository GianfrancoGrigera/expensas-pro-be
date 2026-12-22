namespace ExpensasPro.Services.DTOs.DatosReferencia;

public class CiudadDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string CodigoPostal { get; set; } = string.Empty;
    public int ProvinciaId { get; set; }
}