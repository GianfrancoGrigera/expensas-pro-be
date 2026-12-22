namespace ExpensasPro.Data.Entities;

public class ArchivoPublicacion
{
    public int Id { get; set; }
    public int UsuarioAdministrativoId { get; set; }
    public string Nombre { get; set; } = String.Empty;
    public DateTime FechaProcesamiento { get; set; }
    
    public Usuario Usuario { get; set; }
    public ICollection<Expensa> Expensas { get; set; }
}