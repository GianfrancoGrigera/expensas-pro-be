using System.ComponentModel.DataAnnotations;

namespace ExpensasPro.Api.DTOs.Contratos;

public class UpdateContratoDto
{
    [Required, MaxLength(300)]
    public string Denominacion { get; set; } = string.Empty;
    [Required, MaxLength(200)]
    public string Domicilio { get; set; } = string.Empty;
    [MaxLength(20)]
    public string Telefono { get; set; } = string.Empty;
    [Required, EmailAddress, MaxLength(200)]
    public string EmailPrincipal { get; set; } = string.Empty;
    [Required, MaxLength(50)]
    public string PersonaContacto { get; set; } = string.Empty;
    [Required, EmailAddress, MaxLength(200)]
    public string EmailAdministrador { get; set; } = string.Empty;
    [Required, StringLength(11, MinimumLength = 11)]
    public string Cuit { get; set; } = string.Empty;
    [Required, StringLength(22, MinimumLength = 22)]
    public string Cbu { get; set; } = string.Empty;
    [MaxLength(200)]
    public string DomicilioPuntoPago { get; set; } = string.Empty;
    [Required]
    public int CiudadId { get; set; }
    [Required]
    public int CondicionIvaId { get; set; }
    [Required]
    public int UsuarioRepresentanteId { get; set; }
}