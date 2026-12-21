using ExpensasPro.Api.DTOs.Reportes;

namespace ExpensasPro.Api.Services.Interfaces;

public interface IReportService
{
    Task<IEnumerable<DeudaProcesadaItemDto>> GetDeudaProcesadosAsync(DeudaProcesadaFilterDto filterDto);
}