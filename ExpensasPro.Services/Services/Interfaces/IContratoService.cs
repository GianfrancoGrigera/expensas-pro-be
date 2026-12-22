using ExpensasPro.Services.DTOs.Contratos;

namespace ExpensasPro.Services.Services.Interfaces;

public interface IContratoService
{
    Task<IEnumerable<ContratoResponseDto>> GetAllAsync(ContratoFilterDto filter);
    Task<ContratoResponseDto?> GetByIdAsync(int id);
    Task<ContratoResponseDto> CreateAsync(CreateContratoDto dto);
    Task<ContratoResponseDto?> UpdateAsync(int id, UpdateContratoDto dto);
    Task<IEnumerable<HistorialContratoDto>> GetHistoricalAsync(int contratoId);
    Task<bool> ValidateCodigoAsync(int codigo);
    Task<bool> DeactivateAsync(int id);
    Task<bool> ActivateAsync(int id);
}