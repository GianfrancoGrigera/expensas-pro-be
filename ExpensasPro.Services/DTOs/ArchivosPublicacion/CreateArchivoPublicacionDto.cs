using System.ComponentModel.DataAnnotations;
using ExpensasPro.Services.DTOs.Expensas;

namespace ExpensasPro.Services.DTOs.ArchivosPublicacion;

public class CreateArchivoPublicacionDto
{
    [Required, MaxLength(50)]
    public string Nombre { get; set; } = string.Empty;

    [Required, MinLength(1, ErrorMessage = "El archivo debe contener al menos una expensa.")]
    public List<CreateExpensaItemDto> Expensas { get; set; } = new();
}