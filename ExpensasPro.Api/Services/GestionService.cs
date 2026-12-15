using ExpensasPro.Api.Data;
using ExpensasPro.Api.DTOs.Gestiones;
using ExpensasPro.Api.Entities;
using ExpensasPro.Api.Enums;
using ExpensasPro.Api.Extensions;
using ExpensasPro.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExpensasPro.Api.Services;

public class GestionService : IGestionService
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GestionService(AppDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<IEnumerable<GestionResponseDto>> GetAllAsync(int? contratoId = null, GestionEstado? estado = null)
    {
        var query = _context.Gestiones
            .AsNoTracking()
            .Include(g => g.Contrato)
            .Include(g => g.Usuario)
            .AsQueryable();

        if (contratoId.HasValue)
        {
            query = query.Where(g => g.ContratoId == contratoId.Value);
        }

        if (estado.HasValue)
        {
            query = query.Where(g => g.Estado == estado.Value);
        }

        return await query
            .OrderByDescending(g => g.FechaActualizacion)
            .Select(g => g.MapToDto())
            .ToListAsync();
    }

    public async Task<GestionResponseDto?> GetByIdAsync(int id)
    {
        var gestion = await _context.Gestiones
            .AsNoTracking()
            .Include(g => g.Contrato)
            .Include(g => g.Usuario)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (gestion is null) return null;

        if (!_currentUser.IsAdmin)
            throw new UnauthorizedAccessException("No tienes permiso para acceder a esta gestión.");

        return gestion.MapToDto();
    }

    public async Task<GestionResponseDto> CreateAsync(CreateGestionDto dto)
    {
        if (!_currentUser.IsAdmin)
            throw new UnauthorizedAccessException("No puedes crear gestiones para otro contrato.");

        var usuarioId = _currentUser.UsuarioId
                        ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");

        var ahora = DateTime.Now;

        var gestion = new Gestion
        {
            ContratoId = dto.ContratoId,
            UsuarioReponsableId = dto.UsuarioReponsableId,
            Estado = dto.Estado,
            FechaCreacion = ahora,
            FechaActualizacion = ahora,
            FechaProgramada = dto.FechaProgramada,
            TipoGestion = dto.TipoGestion,
            TipoAsunto = dto.TipoAsunto,
            HistorialCambios = new List<HistorialCambiosGestion>
            {
                new()
                {
                    UsuarioId = usuarioId,
                    FechaCambio = ahora,
                    Comentario = string.IsNullOrWhiteSpace(dto.ComentarioInicial)
                        ? $"Gestión creada en estado '{dto.Estado}'."
                        : dto.ComentarioInicial.Trim()
                }
            }
        };

        await _context.Gestiones.AddAsync(gestion);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(gestion.Id))!;
    }

    public async Task<GestionResponseDto?> UpdateAsync(int id, UpdateGestionDto dto)
    {
        var gestion = await _context.Gestiones.FirstOrDefaultAsync(g => g.Id == id);
        if (gestion is null) return null;

        if (!_currentUser.IsAdmin)
            throw new UnauthorizedAccessException("No tienes permiso para modificar esta gestión.");

        var usuarioId = _currentUser.UsuarioId
                        ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");

        if (gestion.UsuarioReponsableId != dto.UsuarioReponsableId)
        {
            var responsableValido = await _context.Users.AnyAsync(u => u.Id == dto.UsuarioReponsableId && u.Activo);
            if (!responsableValido)
                throw new ArgumentException($"El usuario responsable con ID {dto.UsuarioReponsableId} no existe o está inactivo.");
        }

        // Construir detalle automático de los campos que cambiaron
        var detallesCambio = new List<string>();

        if (gestion.Estado != dto.Estado)
            detallesCambio.Add($"Estado: '{gestion.Estado}' -> '{dto.Estado}'");

        if (gestion.UsuarioReponsableId != dto.UsuarioReponsableId)
            detallesCambio.Add($"Responsable ID: {gestion.UsuarioReponsableId} -> {dto.UsuarioReponsableId}");

        if (gestion.FechaProgramada != dto.FechaProgramada)
            detallesCambio.Add($"Fecha programada: {(gestion.FechaProgramada?.ToString("yyyy-MM-dd HH:mm") ?? "Sin fecha")} -> {(dto.FechaProgramada?.ToString("yyyy-MM-dd HH:mm") ?? "Sin fecha")}");

        if (gestion.TipoGestion != dto.TipoGestion)
            detallesCambio.Add($"Tipo gestión: {gestion.TipoGestion} -> {dto.TipoGestion}");

        if (gestion.TipoAsunto != dto.TipoAsunto)
            detallesCambio.Add($"Tipo asunto: {gestion.TipoAsunto} -> {dto.TipoAsunto}");

        var ahora = DateTime.Now;
        
        gestion.UsuarioReponsableId = dto.UsuarioReponsableId;
        gestion.Estado = dto.Estado;
        gestion.FechaProgramada = dto.FechaProgramada;
        gestion.TipoGestion = dto.TipoGestion;
        gestion.TipoAsunto = dto.TipoAsunto;
        gestion.FechaActualizacion = ahora;

        // Registrar entrada en el historial si hubo cambios de propiedades o se incluyó un comentario
        if (detallesCambio.Count > 0 || !string.IsNullOrWhiteSpace(dto.Comentario))
        {
            var partesComentario = new List<string>();
            if (detallesCambio.Count > 0)
                partesComentario.Add($"[{string.Join(" | ", detallesCambio)}]");

            if (!string.IsNullOrWhiteSpace(dto.Comentario))
                partesComentario.Add(dto.Comentario.Trim());

            await _context.HistorialCambiosGestiones.AddAsync(new HistorialCambiosGestion
            {
                GestionId = gestion.Id,
                UsuarioId = usuarioId,
                FechaCambio = ahora,
                Comentario = string.Join(" - ", partesComentario)
            });
        }

        await _context.SaveChangesAsync();

        return await GetByIdAsync(gestion.Id);
    }

    public async Task<HistorialGestionDto?> AddCommentAsync(int gestionId, AddCommentGestionDto dto)
    {
        var gestion = await _context.Gestiones.FirstOrDefaultAsync(g => g.Id == gestionId);
        if (gestion is null) return null;

        if (!_currentUser.IsAdmin)
            throw new UnauthorizedAccessException("No tienes permiso para comentar en esta gestión.");

        var usuarioId = _currentUser.UsuarioId
                        ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");

        var ahora = DateTime.UtcNow;
        gestion.FechaActualizacion = ahora;

        var entrada = new HistorialCambiosGestion
        {
            GestionId = gestion.Id,
            UsuarioId = usuarioId,
            FechaCambio = ahora,
            Comentario = dto.Comentario.Trim()
        };

        await _context.HistorialCambiosGestiones.AddAsync(entrada);
        await _context.SaveChangesAsync();

        var usuario = await _context.Users.AsNoTracking().FirstAsync(u => u.Id == usuarioId);

        return new HistorialGestionDto
        {
            Id = entrada.Id,
            FechaCambio = entrada.FechaCambio,
            Comentario = entrada.Comentario,
            UsuarioId = usuarioId,
            UsuarioNombre = $"{usuario.Nombre} {usuario.Apellido}".Trim()
        };
    }

    public async Task<IEnumerable<HistorialGestionDto>> GetHistoricalAsync(int gestionId)
    {
        var gestion = await _context.Gestiones.AsNoTracking().FirstOrDefaultAsync(g => g.Id == gestionId);
        if (gestion is null)
            throw new ArgumentException($"No se encontró la gestión con ID {gestionId}.");

        if (!_currentUser.IsAdmin)
            throw new UnauthorizedAccessException("No tienes permiso para ver el historial de esta gestión.");

        return await _context.HistorialCambiosGestiones
            .AsNoTracking()
            .Where(h => h.GestionId == gestionId)
            .Include(h => h.Usuario)
            .OrderByDescending(h => h.FechaCambio)
            .Select(h => new HistorialGestionDto
            {
                Id = h.Id,
                FechaCambio = h.FechaCambio,
                Comentario = h.Comentario,
                UsuarioId = h.UsuarioId,
                UsuarioNombre = $"{h.Usuario.Nombre} {h.Usuario.Apellido}".Trim()
            })
            .ToListAsync();
    }
}