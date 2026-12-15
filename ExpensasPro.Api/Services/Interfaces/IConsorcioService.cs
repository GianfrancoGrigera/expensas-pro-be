using ExpensasPro.Api.DTOs.Consorcios;

namespace ExpensasPro.Api.Services.Interfaces;

public interface IConsorcioService
{
    Task<IEnumerable<ConsorcioResponseDto>> GetAllAsync(int? pedidoId = null);
    Task<ConsorcioResponseDto?> GetByIdAsync(int id);
    Task<ConsorcioResponseDto> CreateAsync(CreateConsorcioDto dto);
    Task<ConsorcioResponseDto?> UpdateAsync(int id, UpdateConsorcioDto dto);
}