using System.ComponentModel.DataAnnotations;

namespace ExpensasPro.Api.DTOs.Consorcios;

public class CreateConsorcioDto
{
    [Required, MaxLength(300)]
    public string Denominacion { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Domicilio { get; set; } = string.Empty;

    [Required, StringLength(11, MinimumLength = 11)]
    public string Cuit { get; set; } = string.Empty;

    [Required, StringLength(22, MinimumLength = 22)]
    public string Cbu { get; set; } = string.Empty;

    [Required, StringLength(11, MinimumLength = 11)]
    public string CbuCuit { get; set; } = string.Empty;

    [Required]
    public int PedidoId { get; set; }

    [Required]
    public int CiudadId { get; set; }

    [Required]
    public int CondicionIvaId { get; set; }
}