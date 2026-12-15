namespace ExpensasPro.Api.DTOs.Expensas;

public class ExpensaResponseDto
{
    public int Id { get; set; }
    public int ArchivoPublicacionId { get; set; }
    public string ArchivoNombre { get; set; } = string.Empty;

    public int ContratoId { get; set; }
    public string ContratoDenominacion { get; set; } = string.Empty;

    public int ConsorcioId { get; set; }
    public string ConsorcioDenominacion { get; set; } = string.Empty;

    public int CodigoUnidadFuncional { get; set; }
    public string Periodo { get; set; } = string.Empty;
    public string? NombreUsuarioFinal { get; set; }
    public string EmailUsuarioFinal { get; set; } = string.Empty;
    public string? Ubicacion { get; set; }

    public DateTime FechaPrimerVencimiento { get; set; }
    public decimal ImportePrimerVencimiento { get; set; }
    public DateTime? FechaSegundoVencimiento { get; set; }
    public decimal? ImporteSegundoVencimiento { get; set; }
    public string CodigoPago { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }
    public DateTime FechaActualizacion { get; set; }
}