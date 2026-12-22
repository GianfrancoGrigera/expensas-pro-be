namespace ExpensasPro.Data.Entities;

public class Ciudad
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string CodigoPostal { get; set; } = string.Empty;
    public int ProvinciaId { get; set; }
    
    public Provincia Provincia { get; set; }
}