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

    public async Task<IEnumerable<GestionResponseDto>> GetAllAsync(GestionFilterDto filter)
    {
        var query = _context.Gestiones
            .Include(g => g.HistorialCambios)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.CodigoContrato))
        {
            var codigoContrato = filter.CodigoContrato.Trim().ToLower();
            query = query.Where(g => g.Contrato.Codigo.ToLower().Contains(codigoContrato));
        }

        if (!string.IsNullOrWhiteSpace(filter.CodigoGestion))
        {
            var termino = filter.CodigoGestion.Trim().ToLower();
            var esNumerico = int.TryParse(termino, out var idGestion);

            query = query.Where(g =>
                esNumerico && g.Id == idGestion);
        }

        if (filter.Estado.HasValue)
        {
            query = query.Where(g => g.Estado == filter.Estado.Value);
        }
        
        if (filter.ResponsableId.HasValue)
        {
            query = query.Where(g => g.UsuarioReponsableId == filter.ResponsableId.Value);
        }

        if (filter.FechaDesde.HasValue)
        {
            var desde = DateTime.SpecifyKind(filter.FechaDesde.Value.Date, DateTimeKind.Utc);
            query = query.Where(g => g.FechaCreacion >= desde);
        }

        if (filter.FechaHasta.HasValue)
        {
            var hastaExclusivo = DateTime.SpecifyKind(filter.FechaHasta.Value.Date.AddDays(1), DateTimeKind.Utc);
            query = query.Where(g => g.FechaCreacion < hastaExclusivo);
        }
        
        return await query
            .OrderByDescending(g => g.FechaCreacion)
            .Select(g => new GestionResponseDto
            {
                Id = g.Id,
                FechaCreacion = g.FechaCreacion,
                FechaActualizacion = g.FechaActualizacion,
                ContratoId = g.ContratoId,
                ContratoCodigo = g.Contrato.Codigo,
                ContratoDenominacion = g.Contrato.Denominacion,
                TipoGestion = g.TipoGestion,
                TipoAsunto = g.TipoAsunto,
                DetalleInicial = g.HistorialCambios.OrderBy(h => h.FechaCambio).FirstOrDefault().Comentario,
                Estado = g.Estado,
                UsuarioReponsableId = g.UsuarioReponsableId,
                UsuarioResponsableNombre = g.Usuario != null 
                    ? $"{g.Usuario.Nombre} {g.Usuario.Apellido}".Trim()
                    : "Sin asignar"
            })
            .ToListAsync();
    }

    public async Task<GestionDetailResponseDto?> GetByIdAsync(int id)
    {
        var usuarioActualId = _currentUser.UsuarioId;

        var gestion = await _context.Gestiones
            .AsNoTracking()
            .Where(g => g.Id == id)
            .Select(g => new GestionDetailResponseDto
            {
                Id = g.Id,
                FechaCreacion = g.FechaCreacion,
                FechaActualizacion = g.FechaActualizacion,
                FechaProgramada = g.FechaProgramada,
                ContratoId = g.ContratoId,
                ContratoCodigo = g.Contrato.Codigo,
                ContratoDenominacion = g.Contrato.Denominacion,
                TipoGestion = g.TipoGestion,
                TipoAsunto = g.TipoAsunto,
                DetalleInicial = g.HistorialCambios.OrderBy(h => h.FechaCambio).FirstOrDefault().Comentario,
                Estado = g.Estado,
                UsuarioReponsableId = g.UsuarioReponsableId,
                UsuarioResponsableNombre = $"{g.Usuario.Nombre} {g.Usuario.Apellido}".Trim(),
                EsResponsableActual = usuarioActualId.HasValue && g.UsuarioReponsableId == usuarioActualId.Value,
                EsEditable = g.Estado == GestionEstado.Abierta ||
                             g.Estado == GestionEstado.Curso ||
                             g.Estado == GestionEstado.Programada,
                PuedeReabrir = g.Estado == GestionEstado.Cerrada,
                HistorialCambios = g.HistorialCambios
                    .OrderByDescending(h => h.FechaCambio)
                    .Select(h => new HistorialGestionDto
                    {
                        Id = h.Id,
                        FechaCambio = h.FechaCambio,
                        UsuarioId = h.UsuarioId,
                        UsuarioNombre = $"{h.Usuario.Nombre} {h.Usuario.Apellido}".Trim(),
                        Comentario = h.Comentario
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (gestion is null)
            return null;

        return gestion;
    }

    public async Task<GestionResponseDto> CreateAsync(CreateGestionDto dto)
    {
        var usuarioId = _currentUser.UsuarioId
                        ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");

        var contrato = await _context.Contratos
                           .AsNoTracking()
                           .Where(c => c.Id == dto.ContratoId)
                           .Select(c => new { c.Id, c.UsuarioRepresentanteId })
                           .FirstOrDefaultAsync()
                       ?? throw new ArgumentException($"El contrato con ID {dto.ContratoId} no existe.");

        var responsableId = dto.UsuarioReponsableId.HasValue && dto.UsuarioReponsableId.Value > 0
            ? dto.UsuarioReponsableId.Value
            : contrato.UsuarioRepresentanteId;
        
        var existeResponsable = await _context.Users.AnyAsync(u => u.Id == responsableId && u.Activo);
        if (!existeResponsable)
            throw new ArgumentException($"El usuario responsable con ID {responsableId} no existe o está inactivo.");

        if (dto.Estado != GestionEstado.Abierta && dto.Estado != GestionEstado.Programada)
            throw new InvalidOperationException("Una nueva gestión solo puede crearse en estado 'Abierto' o 'Programada'.");

        if (dto.Estado == GestionEstado.Programada && !dto.FechaProgramada.HasValue)
            throw new InvalidOperationException("Debe indicar la fecha programada para una gestión en estado 'Programada'.");

        var ahora = DateTime.Now;
        var comentarioLimpio = dto.ComentarioInicial.Trim();

        var gestion = new Gestion
        {
            ContratoId = dto.ContratoId,
            UsuarioReponsableId = responsableId,
            Estado = dto.Estado,
            FechaCreacion = ahora,
            FechaActualizacion = ahora,
            FechaProgramada = dto.Estado == GestionEstado.Programada ? dto.FechaProgramada : null,
            TipoGestion = dto.TipoGestion,
            TipoAsunto = dto.TipoAsunto,
            HistorialCambios = new List<HistorialCambiosGestion>
            {
                new()
                {
                    UsuarioId = usuarioId,
                    FechaCambio = ahora,
                    Comentario = comentarioLimpio
                }
            }
        };
        
        await _context.Gestiones.AddAsync(gestion);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(gestion.Id))!;
    }

    public async Task<GestionResponseDto?> UpdateAsync(int id, UpdateGestionDto dto)
    {
        var gestion = await _context.Gestiones
            .Include(g => g.Usuario)
            .Include(g => g.Contrato)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (gestion is null)
            return null;

        var usuarioId = _currentUser.UsuarioId
                        ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");

        var estadosEditables = new[]
        {
            GestionEstado.Abierta,
            GestionEstado.Curso,
            GestionEstado.Programada
        };
        
        if (!estadosEditables.Contains(gestion.Estado))
            throw new InvalidOperationException($"No se puede editar la gestión porque se encuentra en estado '{gestion.Estado}'.");

        var esResponsableActual = gestion.UsuarioReponsableId == usuarioId;
        var cambiaResponsable = gestion.UsuarioReponsableId != dto.UsuarioReponsableId;
        var cambiaEstado = gestion.Estado != dto.Estado;
        var cambiaFechaProgramada = dto.Estado == GestionEstado.Programada && gestion.FechaProgramada != dto.FechaProgramada;

        if (!esResponsableActual)
        {
            // Si NO es el responsable, solo puede ingresar un comentario
            if (cambiaResponsable || cambiaEstado || cambiaFechaProgramada)
                throw new InvalidOperationException("Solo el usuario responsable de la gestión puede modificar el Responsable o el Estado. Usted únicamente puede agregar un comentario.");

            if (string.IsNullOrWhiteSpace(dto.Comentario))
                throw new InvalidOperationException("Debe ingresar un comentario para registrar novedades en la gestión.");
        }

        var detallesCambio = new List<string>();
        var ahora = DateTime.Now;
        
        // 4. Procesar cambios de Responsable y Estado (solo si es el responsable actual)
        if (esResponsableActual)
        {
            if (cambiaResponsable)
            {
                var nuevoResponsable = await _context.Users
                                           .FirstOrDefaultAsync(u => u.Id == dto.UsuarioReponsableId && u.Activo)
                                       ?? throw new ArgumentException($"El usuario responsable con ID {dto.UsuarioReponsableId} no existe o está inactivo.");

                var nombreAnterior = $"{gestion.Usuario.Nombre} {gestion.Usuario.Apellido}".Trim();
                var nombreNuevo = $"{nuevoResponsable.Nombre} {nuevoResponsable.Apellido}".Trim();

                detallesCambio.Add($"Responsable: '{nombreAnterior}' -> '{nombreNuevo}'");
                gestion.UsuarioReponsableId = nuevoResponsable.Id;
            }

            if (cambiaEstado)
            {
                detallesCambio.Add($"Estado: '{gestion.Estado}' -> '{dto.Estado}'");
                gestion.Estado = dto.Estado;
            }

            if (dto.Estado == GestionEstado.Programada)
            {
                if (!dto.FechaProgramada.HasValue)
                    throw new InvalidOperationException("Debe indicar una fecha programada cuando el estado es 'Programada'.");

                if (gestion.FechaProgramada != dto.FechaProgramada)
                {
                    detallesCambio.Add($"Fecha programada: {(gestion.FechaProgramada?.ToString("dd/MM/yyyy HH:mm") ?? "Sin fecha")} -> {dto.FechaProgramada.Value:dd/MM/yyyy HH:mm}");
                    gestion.FechaProgramada = dto.FechaProgramada;
                }
            }
            else if (gestion.FechaProgramada.HasValue)
            {
                gestion.FechaProgramada = null;
            }
        }
        
        // 5. Registrar entrada en el historial de cambios si hubo modificaciones o comentario
        if (detallesCambio.Count > 0 || !string.IsNullOrWhiteSpace(dto.Comentario))
        {
            gestion.FechaActualizacion = ahora;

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

            await _context.SaveChangesAsync();

            await NotofyResponsibleAsync(gestion.Id);
        }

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
    
    public async Task<bool> NotofyResponsibleAsync(int gestionId)
    {
        var gestion = await _context.Gestiones
            .AsNoTracking()
            .Include(g => g.Contrato)
            .Include(g => g.Usuario)
            .FirstOrDefaultAsync(g => g.Id == gestionId);

        if (gestion is null)
            return false;

        if (gestion.Usuario is null)
            throw new InvalidOperationException("La gestión no tiene un usuario responsable asignado.");

        // TODO: Notificacion interna
        // 1. Registrar notificación interna en base de datos (si ya tienes entidad Notificacion)
        // await _context.Notificaciones.AddAsync(new Notificacion { ... });

        // TODO: Envio de email
        // 2. Enviar correo electrónico mediante tu servicio de email (IEmailService)
        // await _emailService.SendGestionAsignadaAsync(
        //     gestion.UsuarioReponsable.Email,
        //     gestion.UsuarioReponsable.Nombre,
        //     gestion.Id,
        //     gestion.Contrato.Denominacion,
        //     gestion.Detalle);

        await _context.SaveChangesAsync();
        return true;
    }
    
    public async Task<GestionDetailResponseDto?> ReopenAsync(int id)
    {
        var gestion = await _context.Gestiones.FirstOrDefaultAsync(g => g.Id == id);
        if (gestion is null)
            return null;

        var usuarioId = _currentUser.UsuarioId
                        ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");

        if (gestion.Estado != GestionEstado.Cerrada)
            throw new InvalidOperationException($"Solo se pueden reabrir gestiones en estado 'Cerrada'. Estado actual: '{gestion.Estado}'.");

        var ahora = DateTime.Now;
        var estadoAnterior = gestion.Estado;

        gestion.Estado = GestionEstado.Abierta;
        gestion.FechaProgramada = null;
        gestion.FechaActualizacion = ahora;

        await _context.HistorialCambiosGestiones.AddAsync(new HistorialCambiosGestion
        {
            GestionId = gestion.Id,
            UsuarioId = usuarioId,
            FechaCambio = ahora,
            Comentario = $"[Estado: '{estadoAnterior}' -> '{GestionEstado.Abierta}'] - Gestión reabierta."
        });

        await _context.SaveChangesAsync();

        if (gestion.UsuarioReponsableId != usuarioId)
        {
            await NotofyResponsibleAsync(gestion.Id);
        }

        return await GetByIdAsync(gestion.Id);
    }
}