using ExpensasPro.Services.DTOs.DatosReferencia;

namespace ExpensasPro.Services.Services.Interfaces;

public interface IDatosReferenciaService
{
    Task<List<ProvinciaDto>> GetAllProvinciasAsync();
    Task<List<CiudadDto>> GetCiudadesByPronviciaIdAsync(int provinciaId);
    Task<List<CondicionIvaDto>> GetCondicionesIvaAsync();
}