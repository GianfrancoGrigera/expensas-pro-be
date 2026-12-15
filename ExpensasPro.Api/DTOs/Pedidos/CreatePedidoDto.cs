using System.ComponentModel.DataAnnotations;
using ExpensasPro.Api.Enums;

namespace ExpensasPro.Api.DTOs.Pedidos;

public class CreatePedidoDto
{
    [Required]
    public int ContratoId { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    [Required, MaxLength(50)]
    public PedidoEstado Estado { get; set; } = PedidoEstado.Pendiente;
}