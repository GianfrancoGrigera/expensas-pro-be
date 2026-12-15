using System.ComponentModel.DataAnnotations;

namespace ExpensasPro.Api.DTOs.Contratos;

public class CreateContratoDto : IValidatableObject
{
    // --- Sección 1: Datos Generales ---
    [Required, MaxLength(50)]
    public string Codigo { get; set; } = string.Empty;
    [Required, MaxLength(300)]
    public string Denominacion { get; set; } = string.Empty;
    [Required, MaxLength(200)]
    public string Domicilio { get; set; } = string.Empty;
    [Required, MaxLength(20)]
    public string CodigoPostal { get; set; } = string.Empty;
    [Required]
    public int CiudadId { get; set; }
    [MaxLength(20)]
    public string Telefono { get; set; } = string.Empty;
    [Required, EmailAddress, MaxLength(200)]
    public string EmailPrincipal { get; set; } = string.Empty;
    [Required, MaxLength(50)]
    public string PersonaContacto { get; set; } = string.Empty;
    [Required]
    public int UsuarioRepresentanteId { get; set; }
    [Required, EmailAddress, MaxLength(200)]
    public string EmailAdministrador { get; set; } = string.Empty;
    public bool EnvioBoletaUsuarioFinal { get; set; }
    
    // --- Sección 2: Datos de Pagos ---
    [Required]
    public int CondicionIvaId { get; set; }
    [Required, StringLength(11, MinimumLength = 11, ErrorMessage = "El CUIT debe tener exactamente 11 dígitos.")]
    public string Cuit { get; set; } = string.Empty;
    public bool MedioPagoEfectivo { get; set; }
    public bool MedioPagoTransferencia { get; set; }
    [MaxLength(22)]
    public string? Cbu { get; set; }
    [MaxLength(200)]
    public string? DomicilioPuntoPago { get; set; } = string.Empty;
    [MaxLength(20)]
    public string? CodigoPostalPuntoPago { get; set; }
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!MedioPagoEfectivo && !MedioPagoTransferencia)
        {
            yield return new ValidationResult(
                "Debe seleccionar al menos un medio de pago (Efectivo o Transferencia).",
                new[] { nameof(MedioPagoEfectivo), nameof(MedioPagoTransferencia) });
        }

        if (MedioPagoTransferencia)
        {
            if (string.IsNullOrWhiteSpace(Cbu) || Cbu.Trim().Length != 22)
            {
                yield return new ValidationResult(
                    "El CBU es obligatorio y debe tener 22 dígitos cuando el medio de pago Transferencia está habilitado.",
                    new[] { nameof(Cbu) });
            }
        }

        if (MedioPagoEfectivo)
        {
            if (string.IsNullOrWhiteSpace(DomicilioPuntoPago))
            {
                yield return new ValidationResult(
                    "El domicilio del punto de pago es obligatorio cuando el medio de pago Efectivo está habilitado.",
                    new[] { nameof(DomicilioPuntoPago) });
            }

            if (string.IsNullOrWhiteSpace(CodigoPostalPuntoPago))
            {
                yield return new ValidationResult(
                    "El código postal del punto de pago es obligatorio cuando el medio de pago Efectivo está habilitado.",
                    new[] { nameof(CodigoPostalPuntoPago) });
            }
        }
    }
}