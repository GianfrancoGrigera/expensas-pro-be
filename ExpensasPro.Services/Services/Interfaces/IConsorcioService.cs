using ExpensasPro.Services.DTOs.Consorcios;

namespace ExpensasPro.Services.Services.Interfaces;

public interface IConsorcioService
{
    Task<IEnumerable<ConsorcioResponseDto>> GetAllAsync(ConsorcioFilterDto filter);
    Task<ConsorcioResponseDto?> GetByIdAsync(int id);
    Task<ConsorcioResponseDto> CreateAsync(CreateConsorcioDto dto);
    Task<ConsorcioResponseDto?> UpdateAsync(int id, UpdateConsorcioDto dto);
    Task<bool> DeleteAsync(int id);
}