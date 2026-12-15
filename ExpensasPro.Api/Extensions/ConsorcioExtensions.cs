using ExpensasPro.Api.DTOs.Consorcios;
using ExpensasPro.Api.DTOs.Contratos;
using ExpensasPro.Api.Entities;

namespace ExpensasPro.Api.Extensions;

public static class ConsorcioExtensions
{
    public static ConsorcioResponseDto MapToDto(this Consorcio c)
    {
        return new ConsorcioResponseDto
        {
            Id = c.Id,
            Denominacion = c.Denominacion,
            Domicilio = c.Domicilio,
            Cuit = c.Cuit,
            Cbu = c.Cbu,
            CbuCuit = c.CbuCuit,
            PedidoId = c.PedidoId,
            ContratoId = c.Pedido.ContratoId,
            ContratoDenominacion = c.Pedido.Contrato.Denominacion,
            CiudadId = c.CiudadId,
            CiudadNombre = c.Ciudad.Nombre,
            ProvinciaNombre = c.Ciudad.Provincia.Nombre,
            CondicionIvaId = c.CondicionIvaId,
            CondicionIvaDescripcion = c.CondicionIva.Descripcion
        };
    }
}