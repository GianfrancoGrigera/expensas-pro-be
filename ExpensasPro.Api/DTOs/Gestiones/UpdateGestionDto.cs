using System.ComponentModel.DataAnnotations;
using ExpensasPro.Api.Enums;

namespace ExpensasPro.Api.DTOs.Gestiones;

public class UpdateGestionDto
{
    [Required(ErrorMessage = "El responsable es obligatorio.")]
    public int UsuarioReponsableId { get; set; }
    [Required(ErrorMessage = "El estado es obligatorio.")]
    public GestionEstado Estado { get; set; }
    public DateTime? FechaProgramada { get; set; }
    [MaxLength(1000)]
    public string? Comentario { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Estado == GestionEstado.Programada && !FechaProgramada.HasValue)
        {
            yield return new ValidationResult(
                "Debe seleccionar una fecha programada cuando el estado es 'Programada'.",
                new[] { nameof(FechaProgramada) });
        }
    }
}