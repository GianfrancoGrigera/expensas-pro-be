using ExpensasPro.Data.Enums;

namespace ExpensasPro.Services.Extensions;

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