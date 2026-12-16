using ExpensasPro.Api.DTOs.Consorcios;
using ExpensasPro.Api.Entities;
using ExpensasPro.Api.Enums;

namespace ExpensasPro.Api.Extensions;

public static class PedidoExtensions
{
    public static string MapToText(this PedidoEstado estado)
    {
        return estado switch
        {
            PedidoEstado.Pendiente => "Pendiente",
            PedidoEstado.Activo => "Activo",
            PedidoEstado.Inactivo => "Inactivo",
            PedidoEstado.Cancelado => "Cancelado",
            _ => throw new ArgumentOutOfRangeException(nameof(estado), estado, null)
        };
    }
}