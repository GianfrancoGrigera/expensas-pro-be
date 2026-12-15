using ExpensasPro.Api.DTOs.Expensas;
using ExpensasPro.Api.Entities;

namespace ExpensasPro.Api.Extensions;

public static class ExpensaExtensions
{
    public static ExpensaResponseDto MapToDto(this Expensa e)
    {
        return new ExpensaResponseDto
        {
            Id = e.Id,
            ArchivoPublicacionId = e.ArchivoPublicacionId,
            ArchivoNombre = e.ArchivoPublicacion.Nombre,
            ContratoId = e.ContratoId,
            ContratoDenominacion = e.Contrato.Denominacion,
            ConsorcioId = e.ConsorcioId,
            ConsorcioDenominacion = e.Consorcio.Denominacion,
            CodigoUnidadFuncional = e.CodigoUnidadFuncional,
            Periodo = e.Periodo,
            NombreUsuarioFinal = e.NombreUsuarioFinal,
            EmailUsuarioFinal = e.EmailUsuarioFinal,
            Ubicacion = e.Ubicacion,
            FechaPrimerVencimiento = e.FechaPrimerVencimiento,
            ImportePrimerVencimiento = e.ImportePrimerVencimiento,
            FechaSegundoVencimiento = e.FechaSegundoVencimiento,
            ImporteSegundoVencimiento = e.ImporteSegundoVencimiento,
            CodigoPago = e.CodigoPago,
            FechaCreacion = e.FechaCreacion,
            FechaActualizacion = e.FechaActualizacion
        };
    }
}