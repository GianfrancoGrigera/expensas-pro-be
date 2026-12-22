using System.ComponentModel.DataAnnotations;

namespace ExpensasPro.Services.DTOs.Consorcios;

public class CreateConsorcioDto
{
    [Required]
    public int Codigo { get; set; }
    [Required, MaxLength(300)]
    public string Denominacion { get; set; } = string.Empty;
    [Required, MaxLength(200)]
    public string Domicilio { get; set; } = string.Empty;
    public int? UnidadesFuncionales { get; set; }
    [StringLength(11, MinimumLength = 11, ErrorMessage = "El CUIT debe tener exactamente 11 dígitos.")]
    public string? Cuit { get; set; } = string.Empty;
    [StringLength(22, MinimumLength = 22, ErrorMessage = "El CBU debe tener exactamente 22 dígitos.")]
    public string? Cbu { get; set; } = string.Empty;
    [StringLength(11, MinimumLength = 11, ErrorMessage = "El CUIT asociado al CBU debe tener exactamente 11 dígitos.")]
    public string? CbuCuit { get; set; } = string.Empty;
    [Required]
    public int PedidoId { get; set; }
    [Required]
    public int CiudadId { get; set; }
    [Required]
    public int CondicionIvaId { get; set; }
    [Required]
    public bool BarrioPrivado { get; set; }
}