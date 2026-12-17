using ExpensasPro.Api.DTOs.Expensas;
using ExpensasPro.Api.Entities;

namespace ExpensasPro.Api.Extensions;

public static class ExpensaExtensions
{
    public static ReporteDeudaProcesadaDto MapToDto(this Expensa e)
    {
        return new ReporteDeudaProcesadaDto
        {
            ArchivoPublicacionId = e.ArchivoPublicacionId,
            ContratoId = e.ContratoId,
            ContratoDenominacion = e.Contrato.Denominacion,
            ConsorcioId = e.ConsorcioId,
            ConsorcioDenominacion = e.Consorcio.Denominacion
        };
    }
}