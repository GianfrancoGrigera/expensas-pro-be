using ExpensasPro.Api.Data;
using ExpensasPro.Api.DTOs.Pedidos;
using ExpensasPro.Api.Entities;
using ExpensasPro.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExpensasPro.Api.Services;

public class PedidoService : IPedidoService
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public PedidoService(AppDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }
    
    public async Task<IEnumerable<PedidoResponseDto>> GetAllAsync(int? contratoId = null)
    {
        var query = _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Contrato)
            .Include(p => p.Consorcios)
            .AsQueryable();

        if (contratoId.HasValue)
        {
            query = query.Where(p => p.ContratoId == contratoId.Value);
        }

        return await query
            .OrderByDescending(p => p.Id)
            .Select(p => new PedidoResponseDto
            {
                Id = p.Id,
                ContratoId = p.ContratoId,
                ContratoDenominacion = p.Contrato.Denominacion,
                Estado = p.Estado,
                FechaCreacion = p.FechaCreacion,
                CantidadConsorcios = p.Consorcios.Count
            })
            .ToListAsync();
    }
    
    public async Task<PedidoResponseDto?> GetByIdAsync(int id)
    {
        var pedido = await _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Contrato)
            .Include(p => p.Consorcios)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pedido is null) return null;

        if (!_currentUser.IsAdmin)
            throw new UnauthorizedAccessException("No tienes permiso para acceder a este pedido.");

        return new PedidoResponseDto
        {
            Id = pedido.Id,
            ContratoId = pedido.ContratoId,
            ContratoDenominacion = pedido.Contrato.Denominacion,
            Estado = pedido.Estado,
            FechaCreacion = pedido.FechaCreacion,
            CantidadConsorcios = pedido.Consorcios.Count
        };
    }
    
    public async Task<PedidoResponseDto> CreateAsync(CreatePedidoDto dto)
    {
        if (!_currentUser.IsAdmin)
            throw new UnauthorizedAccessException("No puedes crear pedidos para otro contrato.");

        var existeContrato = await _context.Contratos.AnyAsync(c => c.Id == dto.ContratoId);
        if (!existeContrato)
            throw new ArgumentException($"El contrato con ID {dto.ContratoId} no existe.");

        var pedido = new Pedido
        {
            ContratoId = dto.ContratoId,
            Estado = dto.Estado,
            FechaCreacion = DateTime.Now,
            FechaAprobacion = null
        };

        await _context.Pedidos.AddAsync(pedido);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(pedido.Id))!;
    }
    
    public async Task<IEnumerable<HistorialPedidoDto>> GetHistoricalsAsync(int pedidoId)
    {
        var pedido = await _context.Pedidos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == pedidoId);
        if (pedido is null)
            throw new ArgumentException($"No se encontró el pedido con ID {pedidoId}.");

        if (!_currentUser.IsAdmin)
            throw new UnauthorizedAccessException("No tienes permiso para ver el historial de este pedido.");

        return await _context.HistorialCambiosPedidos
            .AsNoTracking()
            .Where(h => h.PedidoId == pedidoId)
            .Include(h => h.Usuario)
            .OrderByDescending(h => h.FechaCambio)
            .Select(h => new HistorialPedidoDto
            {
                Id = h.Id,
                PropiedadCambio = h.PropiedadCambio,
                ValorPrevio = h.ValorPrevio,
                FechaCambio = h.FechaCambio,
                UsuarioId = h.UsuarioId,
                UsuarioNombre = $"{h.Usuario.Nombre} {h.Usuario.Apellido}".Trim()
            })
            .ToListAsync();
    }
}