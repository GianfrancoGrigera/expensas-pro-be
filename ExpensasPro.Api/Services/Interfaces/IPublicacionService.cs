using ExpensasPro.Api.DTOs.ArchivosPublicacion;
using ExpensasPro.Api.DTOs.Expensas;

namespace ExpensasPro.Api.Services.Interfaces;

public interface IPublicacionService
{
    // Archivos de Publicación
    Task<IEnumerable<ArchivoPublicacionResponseDto>> GetArchivosPublicacionAsync();
    Task<ArchivoPublicacionResponseDto?> GetArchivoPublicacionByIdAsync(int id);
    Task<ArchivoPublicacionResponseDto> ProcessArchivoAsync(CreateArchivoPublicacionDto dto);
    Task<bool> DeleteArchivoPublicacionAsync(int id);

    // Expensas
    Task<IEnumerable<ExpensaResponseDto>> GetExpensasAsync(
        int? contratoId = null,
        int? consorcioId = null,
        int? archivoId = null,
        string? periodo = null);

    Task<ExpensaResponseDto?> GetExpensasByIdAsync(int id);
    Task<ExpensaResponseDto?> GetExpensasByCodigoPagoAsync(string codigoPago);
}