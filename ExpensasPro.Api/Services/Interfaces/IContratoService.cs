using ExpensasPro.Api.DTOs.Contratos;

namespace ExpensasPro.Api.Services.Interfaces;

public interface IContratoService
{
    Task<IEnumerable<ContratoResponseDto>> GetAllAsync();
    Task<ContratoResponseDto?> GetByIdAsync(int id);
    Task<ContratoResponseDto> CreateAsync(CreateContratoDto dto);
    Task<ContratoResponseDto?> UpdateAsync(int id, UpdateContratoDto dto);
    Task<IEnumerable<HistorialContratoDto>> GetHistoricalAsync(int contratoId);
}