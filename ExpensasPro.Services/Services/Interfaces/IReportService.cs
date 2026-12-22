using ExpensasPro.Services.DTOs.Reportes;

namespace ExpensasPro.Services.Services.Interfaces;

public interface IReportService
{
    Task<IEnumerable<DeudaProcesadaItemDto>> GetDeudaProcesadosAsync(DeudaProcesadaFilterDto filterDto);
}