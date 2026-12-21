using ExpensasPro.Api.DTOs.Expensas;

namespace ExpensasPro.Api.Services.Interfaces;

public interface ICargaExpensasService
{
    Task<CargaExpensaResultDto> ProcesarAsync(int consorcioId, IFormFile archivo, bool esConvenioCuotas);

    Task EnviarBoletasAsync(int archivoPublicacionId);
}