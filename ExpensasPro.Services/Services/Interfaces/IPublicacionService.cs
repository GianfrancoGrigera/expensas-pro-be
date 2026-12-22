using ExpensasPro.Services.DTOs.ArchivosPublicacion;
using ExpensasPro.Services.DTOs.Expensas;

namespace ExpensasPro.Services.Services.Interfaces;

public interface IPublicacionService
{
    Task<IEnumerable<ArchivoPublicacionResponseDto>> GetArchivosPublicacionAsync();
    Task<ArchivoPublicacionResponseDto?> GetArchivoPublicacionByIdAsync(int id);
    Task<ArchivoPublicacionResponseDto> ProcessArchivoAsync(CreateArchivoPublicacionDto dto);
    Task<bool> DeleteArchivoPublicacionAsync(int id);

    Task<IEnumerable<ReporteDeudaProcesadaDto>> GetExpensasAsync(
        int? contratoId = null,
        int? consorcioId = null,
        int? archivoId = null,
        string? periodo = null);

    Task<ReporteDeudaProcesadaDto?> GetExpensasByIdAsync(int id);
    Task<ReporteDeudaProcesadaDto?> GetExpensasByCodigoPagoAsync(string codigoPago);
    Task<IEnumerable<ReporteDeudaProcesadaDto>> GetProcessedExpensasAsync(
        ReporteDeudaProcesadaFilterDto filter);
}