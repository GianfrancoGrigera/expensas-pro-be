using System.ComponentModel.DataAnnotations;
using ExpensasPro.Api.Enums;

namespace ExpensasPro.Api.DTOs.Gestiones;

public class CreateGestionDto
{
    [Required(ErrorMessage = "Debe seleccionar un cliente/contrato.")]
    public int ContratoId { get; set; }
    [Required(ErrorMessage = "El tipo de gestión es obligatorio.")]
    public int TipoGestion { get; set; }
    [Required(ErrorMessage = "El tipo de asunto es obligatorio.")]
    public int TipoAsunto { get; set; }
    public int? UsuarioReponsableId { get; set; }
    public GestionEstado Estado { get; set; }
    public DateTime? FechaProgramada { get; set; }
    [Required(ErrorMessage = "El comentario inicial es obligatorio.")]
    [MaxLength(1000)]
    public string ComentarioInicial { get; set; } = string.Empty;
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Estado != GestionEstado.Abierta && Estado != GestionEstado.Programada)
        {
            yield return new ValidationResult(
                "Al crear una gestión solo se permiten los estados 'Abierto' o 'Programada'.",
                new[] { nameof(Estado) });
        }

        if (Estado == GestionEstado.Programada && !FechaProgramada.HasValue)
        {
            yield return new ValidationResult(
                "Debe seleccionar una fecha programada cuando el estado es 'Programada'.",
                new[] { nameof(FechaProgramada) });
        }
    }
}