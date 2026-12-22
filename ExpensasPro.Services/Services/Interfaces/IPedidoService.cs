using ExpensasPro.Services.DTOs.Pedidos;

namespace ExpensasPro.Services.Services.Interfaces;

public interface IPedidoService
{
    Task<IEnumerable<PedidoResponseDto>> GetAllAsync(PedidoFilterDto filter);
    Task<PedidoResponseDto?> GetByIdAsync(int id);
    Task<PedidoResponseDto> CreateAsync(CreatePedidoDto dto);
    Task<IEnumerable<HistorialPedidoDto>> GetHistoricalsAsync(int pedidoId);
    Task<bool> ActivateAsync(int id);
    Task<bool> CancelAsync(int id);
    Task<PedidoResponseDto?> DuplicateAsync(int id, bool confirmarConDeuda = false);
    Task<byte[]> ExportConsorciosAsync(int pedidoId, string? search);
    Task<byte[]> GenerateAnexoAsync(int pedidoId);
}