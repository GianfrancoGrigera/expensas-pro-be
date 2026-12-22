namespace ExpensasPro.Data.Entities;

public class Consorcio
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public int CondicionIvaId { get; set; }
    public int CiudadId { get; set; }
    public int Codigo { get; set; }
    public string Denominacion { get; set; } = string.Empty;
    public string Domicilio { get; set; } = string.Empty;
    public int? UnidadesFuncionales { get; set; }
    public string? Cuit { get; set; }
    public bool BarrioPrivado { get; set; }
    public string? Cbu { get; set; } = string.Empty;
    public string? CbuCuit { get; set; } = string.Empty;
    
    public Pedido Pedido { get; set; }
    public CondicionIva CondicionIva { get; set; }
    public Ciudad Ciudad { get; set; }
}