using ExpensasPro.Data.Entities;
using ExpensasPro.Services.DTOs.Expensas;

namespace ExpensasPro.Services.Extensions;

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