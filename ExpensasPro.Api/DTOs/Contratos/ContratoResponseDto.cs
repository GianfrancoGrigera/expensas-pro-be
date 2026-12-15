namespace ExpensasPro.Api.DTOs.Contratos;

public class ContratoResponseDto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Denominacion { get; set; } = string.Empty;
    public string Domicilio { get; set; } = string.Empty;
    public string? Telefono { get; set; } = string.Empty;
    public string EmailPrincipal { get; set; } = string.Empty;
    public string? PersonaContacto { get; set; } = string.Empty;
    public string EmailAdministrador { get; set; } = string.Empty;
    public string Cuit { get; set; } = string.Empty;
    public string Cbu { get; set; } = string.Empty;
    public string? DomicilioPuntoPago { get; set; } = string.Empty;
    public int CiudadId { get; set; }
    public string CiudadNombre { get; set; } = string.Empty;
    public int ProvinciaId { get; set; }
    public string ProvinciaNombre { get; set; } = string.Empty;
    public int CondicionIvaId { get; set; }
    public string CondicionIvaDescripcion { get; set; } = string.Empty;
    public int UsuarioRepresentanteId { get; set; }
    public string UsuarioRepresentanteNombre { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public bool EnvioBoleta { get; set; }
    public bool MedioPagoEfectivo { get; set; }
    public bool MedioPagoTransferencia   { get; set; }
}