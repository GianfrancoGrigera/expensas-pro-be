namespace ExpensasPro.Api.Entities;

public class Contrato
{
    public int Id { get; set; }
    public string Codigo { get; set; } = String.Empty;
    public int UsuarioRepresentanteId { get; set; }
    public int CiudadId { get; set; }
    public int CondicionIvaId { get; set; }
    public string Denominacion { get; set; } = String.Empty;
    public string Domicilio { get; set; } = String.Empty;
    public string? Telefono { get; set; }
    public string EmailPrincipal { get; set; } = String.Empty;
    public string? PersonaContacto { get; set; }
    public string EmailAdministrador { get; set; } = String.Empty;
    public bool EnvioBoleta { get; set; }
    public string Cuit { get; set; } = String.Empty;
    public bool MedioPagoEfectivo { get; set; }
    public bool MedioPagoTransferencia { get; set; }
    public string Cbu { get; set; } = string.Empty;
    public string? DomicilioPuntoPago { get; set; }
    public bool Activo { get; set; }

    public Usuario UsuarioRepresentante { get; set; }
    public Ciudad Ciudad { get; set; }
    public CondicionIva CondicionIva { get; set; }
    public ICollection<HistorialCambiosContrato> HistorialCambios { get; set; }
}