namespace ExpensasPro.Services.DTOs.Contratos;

public class ContratoFilterDto
{
    /// <summary>
    /// Filtra por Denominación o por Código/ID del contrato.
    /// </summary>
    public string? Busqueda { get; set; }

    /// <summary>
    /// Filtra por estado (ej: true = Activo, false = Inactivo).
    /// </summary>
    public bool? Activo { get; set; }

    /// <summary>
    /// Filtra por el ID de la Provincia asociada a la Ciudad del contrato.
    /// </summary>
    public int? ProvinciaId { get; set; }
}