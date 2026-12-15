using ExpensasPro.Api.Data;
using ExpensasPro.Api.DTOs.Consorcios;
using ExpensasPro.Api.Entities;
using ExpensasPro.Api.Extensions;
using ExpensasPro.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExpensasPro.Api.Services;

public class ConsorcioService : IConsorcioService
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public ConsorcioService(AppDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<IEnumerable<ConsorcioResponseDto>> GetAllAsync(int? pedidoId = null)
    {
        var query = _context.Consorcios
            .AsNoTracking()
            .Include(c => c.Pedido).ThenInclude(p => p.Contrato)
            .Include(c => c.Ciudad).ThenInclude(ciu => ciu.Provincia)
            .Include(c => c.CondicionIva)
            .AsQueryable();

        if (pedidoId.HasValue)
        {
            query = query.Where(c => c.PedidoId == pedidoId.Value);
        }

        return await query
            .OrderBy(c => c.Denominacion)
            .Select(c => c.MapToDto())
            .ToListAsync();
    }
    
    public async Task<ConsorcioResponseDto?> GetByIdAsync(int id)
    {
        var consorcio = await _context.Consorcios
            .AsNoTracking()
            .Include(c => c.Pedido).ThenInclude(p => p.Contrato)
            .Include(c => c.Ciudad).ThenInclude(ciu => ciu.Provincia)
            .Include(c => c.CondicionIva)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (consorcio is null) return null;

        if (!_currentUser.IsAdmin)
            throw new UnauthorizedAccessException("No tienes permiso para acceder a este consorcio.");

        return consorcio.MapToDto();
    }
    
    public async Task<ConsorcioResponseDto> CreateAsync(CreateConsorcioDto dto)
    {
        var pedido = await _context.Pedidos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == dto.PedidoId)
                     ?? throw new ArgumentException($"El pedido con ID {dto.PedidoId} no existe.");

        if (!_currentUser.IsAdmin)
            throw new UnauthorizedAccessException("No puedes agregar consorcios a un pedido de otro contrato.");

        await ValidateReferencesAsync(dto.CiudadId, dto.CondicionIvaId);

        var consorcio = new Consorcio
        {
            Denominacion = dto.Denominacion.Trim(),
            Domicilio = dto.Domicilio.Trim(),
            Cuit = dto.Cuit.Trim(),
            Cbu = dto.Cbu.Trim(),
            CbuCuit = dto.CbuCuit.Trim(),
            PedidoId = dto.PedidoId,
            CiudadId = dto.CiudadId,
            CondicionIvaId = dto.CondicionIvaId
        };

        await _context.Consorcios.AddAsync(consorcio);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(consorcio.Id))!;
    }
    
    public async Task<ConsorcioResponseDto?> UpdateAsync(int id, UpdateConsorcioDto dto)
    {
        var consorcio = await _context.Consorcios
            .Include(c => c.Pedido)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (consorcio is null) return null;

        if (!_currentUser.IsAdmin)
            throw new UnauthorizedAccessException("No tienes permiso para modificar este consorcio.");

        await ValidateReferencesAsync(dto.CiudadId, dto.CondicionIvaId);

        consorcio.Denominacion = dto.Denominacion.Trim();
        consorcio.Domicilio = dto.Domicilio.Trim();
        consorcio.Cuit = dto.Cuit.Trim();
        consorcio.Cbu = dto.Cbu.Trim();
        consorcio.CbuCuit = dto.CbuCuit.Trim();
        consorcio.CiudadId = dto.CiudadId;
        consorcio.CondicionIvaId = dto.CondicionIvaId;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(consorcio.Id);
    }
    
    private async Task ValidateReferencesAsync(int ciudadId, int condicionIvaId)
    {
        if (!await _context.Ciudades.AnyAsync(c => c.Id == ciudadId))
            throw new ArgumentException($"La ciudad con ID {ciudadId} no existe.");

        if (!await _context.CondicionesIva.AnyAsync(c => c.Id == condicionIvaId))
            throw new ArgumentException($"La condición de IVA con ID {condicionIvaId} no existe.");
    }
}