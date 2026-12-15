using ExpensasPro.Api.DTOs.Gestiones;
using ExpensasPro.Api.Enums;

namespace ExpensasPro.Api.Services.Interfaces;

public interface IGestionService
{
    Task<IEnumerable<GestionResponseDto>> GetAllAsync(int? contratoId = null, GestionEstado? estado = null);
    Task<GestionResponseDto?> GetByIdAsync(int id);
    Task<GestionResponseDto> CreateAsync(CreateGestionDto dto);
    Task<GestionResponseDto?> UpdateAsync(int id, UpdateGestionDto dto);
    Task<HistorialGestionDto?> AddCommentAsync(int gestionId, AddCommentGestionDto dto);
    Task<IEnumerable<HistorialGestionDto>> GetHistoricalAsync(int gestionId);
}