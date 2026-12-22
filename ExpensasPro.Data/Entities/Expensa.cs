using System.ComponentModel.DataAnnotations.Schema;

namespace ExpensasPro.Data.Entities;

public class Expensa
{
    public int Id { get; set; }
    public int ConsorcioId { get; set; }
    public int ContratoId { get; set; }
    public int ArchivoPublicacionId { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaActualizacion { get; set; }
    public int CodigoUnidadFuncional { get; set; }
    public string Periodo { get; set; } = String.Empty;
    public string? NombreUsuarioFinal { get; set; }
    public string EmailUsuarioFinal { get; set; } = String.Empty;
    public string? Ubicacion { get; set; }
    public DateTime FechaPrimerVencimiento { get; set; }
    public decimal ImportePrimerVencimiento { get; set; }
    public DateTime? FechaSegundoVencimiento { get; set; }
    public decimal? ImporteSegundoVencimiento { get; set; }
    public string CodigoPago { get; set; } = string.Empty;
    
    public Consorcio Consorcio { get; set; }
    public Contrato Contrato { get; set; }
    public ArchivoPublicacion ArchivoPublicacion { get; set; }
    
    [NotMapped]
    public DateTime UltimoVencimiento
    {
        get
        {
            return FechaSegundoVencimiento ?? FechaPrimerVencimiento;
        }
    }
}