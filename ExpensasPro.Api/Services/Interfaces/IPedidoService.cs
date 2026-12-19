using ExpensasPro.Api.DTOs.Pedidos;

namespace ExpensasPro.Api.Services.Interfaces;

public interface IPedidoService
{
    Task<IEnumerable<PedidoResponseDto>> GetAllAsync(PedidoFilterDto filter);
    Task<PedidoResponseDto?> GetByIdAsync(int id);
    Task<PedidoResponseDto> CreateAsync(CreatePedidoDto dto);
    Task<IEnumerable<HistorialPedidoDto>> GetHistoricalsAsync(int pedidoId);
    Task<bool> ActivateAsync(int id);
    Task<bool> CancelAsync(int id);
    Task<PedidoResponseDto?> DuplicateAsync(int id, bool confirmarConDeuda = false);
    Task<byte[]> ExportConsorcios(int pedidoId, string? search);
}