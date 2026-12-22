using ExpensasPro.Data.Entities;
using ExpensasPro.Services.DTOs.Contratos;

namespace ExpensasPro.Services.Extensions;

public static class ContratoExtensions
{
    public static ContratoResponseDto MapToDto(this Contrato c)
    {
        return new ContratoResponseDto
        {
            Id = c.Id,
            Denominacion = c.Denominacion,
            Domicilio = c.Domicilio,
            Telefono = c.Telefono,
            EmailPrincipal = c.EmailPrincipal,
            PersonaContacto = c.PersonaContacto,
            EmailAdministrador = c.EmailAdministrador,
            Cuit = c.Cuit,
            Cbu = c.Cbu,
            DomicilioPuntoPago = c.DomicilioPuntoPago,
            CiudadId = c.CiudadId,
            CiudadNombre = c.Ciudad.Nombre,
            ProvinciaNombre = c.Ciudad.Provincia.Nombre,
            CondicionIvaId = c.CondicionIvaId,
            CondicionIvaDescripcion = c.CondicionIva.Descripcion,
            UsuarioRepresentanteId = c.UsuarioRepresentanteId,
            UsuarioRepresentanteNombre = $"{c.UsuarioRepresentante.Nombre} {c.UsuarioRepresentante.Apellido}".Trim()
        };
    }
}