using System.ComponentModel.DataAnnotations;

namespace ExpensasPro.Api.DTOs.Gestiones;

public class AddCommentGestionDto
{
    [Required, MaxLength(1000)]
    public string Comentario { get; set; } = string.Empty;
}