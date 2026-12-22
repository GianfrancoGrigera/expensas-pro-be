using System.ComponentModel.DataAnnotations;

namespace ExpensasPro.Services.DTOs.Expensas;

public class CreateExpensaItemDto
{
    [Required]
    public int ConsorcioId { get; set; }

    [Required]
    public int ContratoId { get; set; }

    [Required]
    public int CodigoUnidadFuncional { get; set; }

    [Required, MaxLength(50)]
    public string Periodo { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? NombreUsuarioFinal { get; set; }

    [Required, EmailAddress, MaxLength(80)]
    public string EmailUsuarioFinal { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Ubicacion { get; set; }

    [Required]
    public DateTime FechaPrimerVencimiento { get; set; }

    [Required]
    public decimal ImportePrimerVencimiento { get; set; }

    public DateTime? FechaSegundoVencimiento { get; set; }

    public decimal? ImporteSegundoVencimiento { get; set; }

    [Required, MaxLength(16)]
    public string CodigoPago { get; set; } = string.Empty;
}