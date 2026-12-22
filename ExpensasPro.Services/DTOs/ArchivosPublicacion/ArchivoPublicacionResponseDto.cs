namespace ExpensasPro.Services.DTOs.ArchivosPublicacion;

public class ArchivoPublicacionResponseDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaProcesamiento { get; set; }
    public int UsuarioAdministrativoId { get; set; }
    public string UsuarioAdministrativoNombre { get; set; } = string.Empty;
    public int CantidadExpensas { get; set; }
    public decimal MontoTotalPrimerVencimiento { get; set; }
}