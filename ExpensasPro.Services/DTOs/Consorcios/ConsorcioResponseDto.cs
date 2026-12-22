namespace ExpensasPro.Services.DTOs.Consorcios;

public class ConsorcioResponseDto
{
    public int Id { get; set; }
    public int Codigo { get; set; }
    public string Denominacion { get; set; } = string.Empty;
    public string Domicilio { get; set; } = string.Empty;
    public string? Cuit { get; set; } = string.Empty;
    public string? Cbu { get; set; } = string.Empty;
    public string? CbuCuit { get; set; } = string.Empty;
    public int PedidoId { get; set; }
    public int ContratoId { get; set; }
    public string ContratoDenominacion { get; set; } = string.Empty;
    public int CiudadId { get; set; }
    public string CiudadNombre { get; set; } = string.Empty;
    public string ProvinciaNombre { get; set; } = string.Empty;
    public int CondicionIvaId { get; set; }
    public string CondicionIvaDescripcion { get; set; } = string.Empty;
    public int? UnidadesFuncionales { get; set; }
    public bool BarrioPrivado { get; set; }
    public int ProvinciaId { get; set; }
}