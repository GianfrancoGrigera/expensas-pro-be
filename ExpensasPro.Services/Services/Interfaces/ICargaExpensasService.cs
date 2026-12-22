using ExpensasPro.Services.DTOs.Expensas;
using Microsoft.AspNetCore.Http;

namespace ExpensasPro.Services.Services.Interfaces;

public interface ICargaExpensasService
{
    Task<CargaExpensaResultDto> ProcesarAsync(int consorcioId, IFormFile archivo, bool esConvenioCuotas);

    Task EnviarBoletasAsync(int archivoPublicacionId);
}