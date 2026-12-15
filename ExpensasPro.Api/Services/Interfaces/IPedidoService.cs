using ExpensasPro.Api.DTOs.Pedidos;

namespace ExpensasPro.Api.Services.Interfaces;

public interface IPedidoService
{
    Task<IEnumerable<PedidoResponseDto>> GetAllAsync(int? contratoId = null);
    Task<PedidoResponseDto?> GetByIdAsync(int id);
    Task<PedidoResponseDto> CreateAsync(CreatePedidoDto dto);
    Task<IEnumerable<HistorialPedidoDto>> GetHistoricalsAsync(int pedidoId);
}