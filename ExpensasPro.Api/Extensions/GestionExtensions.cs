using ExpensasPro.Api.DTOs.Gestiones;
using ExpensasPro.Api.Entities;

namespace ExpensasPro.Api.Extensions;

public static class GestionExtensions
{
    public static GestionResponseDto MapToDto(this Gestion g)
    {
        return new GestionResponseDto
        {
            Id = g.Id,
            ContratoId = g.ContratoId,
            ContratoDenominacion = g.Contrato.Denominacion,
            UsuarioReponsableId = g.UsuarioReponsableId,
            UsuarioResponsableNombre = $"{g.Usuario.Nombre} {g.Usuario.Apellido}".Trim(),
            Estado = g.Estado,
            EstadoDescripcion = g.Estado.ToString(),
            FechaCreacion = g.FechaCreacion,
            FechaActualizacion = g.FechaActualizacion,
            FechaProgramada = g.FechaProgramada,
            TipoGestion = g.TipoGestion,
            TipoAsunto = g.TipoAsunto
        };
    }
}