using System.ComponentModel.DataAnnotations;
using ExpensasPro.Api.Enums;

namespace ExpensasPro.Api.DTOs.Gestiones;

public class CreateGestionDto
{
    [Required]
    public int ContratoId { get; set; }

    [Required]
    public int UsuarioReponsableId { get; set; }

    public GestionEstado Estado { get; set; }

    public DateTime? FechaProgramada { get; set; }

    [Required]
    public int TipoGestion { get; set; }

    [Required]
    public int TipoAsunto { get; set; }

    [MaxLength(1000)]
    public string? ComentarioInicial { get; set; }
}