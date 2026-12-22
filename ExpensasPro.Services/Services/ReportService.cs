using ExpensasPro.Data.Data;
using ExpensasPro.Services.DTOs.Reportes;
using ExpensasPro.Services.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExpensasPro.Services.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _context;

    public ReportService(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<IEnumerable<DeudaProcesadaItemDto>> GetDeudaProcesadosAsync(DeudaProcesadaFilterDto filterDto)
    {
        var hoy = DateTime.Today;

        var query = _context.Expensas
            .Include(e => e.Consorcio)
            .Include(e => e.Contrato)
            .Include(e => e.ArchivoPublicacion)
            .Select(d => new
            {
                d.Id,
                d.ArchivoPublicacion.FechaProcesamiento,
                d.FechaPrimerVencimiento,
                d.FechaSegundoVencimiento,
                CodigoContrato = d.Contrato.Codigo,
                CodigoConsorcio = d.Consorcio.Codigo,
                d.ImportePrimerVencimiento
            });

        if (filterDto.FechaDesde.HasValue)
        {
            var desde = filterDto.FechaDesde.Value.Date;
            query = query.Where(x => x.FechaProcesamiento >= desde);
        }

        if (filterDto.FechaHasta.HasValue)
        {
            var hastaExclusivo = filterDto.FechaHasta.Value.Date.AddDays(1);
            query = query.Where(x => x.FechaProcesamiento < hastaExclusivo);
        }

        if (!string.IsNullOrWhiteSpace(filterDto.CodigoContrato))
        {
            var codCtr = filterDto.CodigoContrato.Trim();
            query = query.Where(x => x.CodigoContrato.ToString() == codCtr);
        }

        if (filterDto.CodigoConsorcio.HasValue)
        {
            query = query.Where(x => x.CodigoConsorcio == filterDto.CodigoConsorcio.Value);
        }

        // Agrupamos por carga + contrato + consorcio para calcular totales y vigencia
        var agrupado = await query
            .GroupBy(x => new
            {
                x.Id,
                x.FechaProcesamiento,
                x.FechaPrimerVencimiento,
                x.FechaSegundoVencimiento,
                x.CodigoContrato,
                x.CodigoConsorcio
            })
            .Select(g => new
            {
                CargaExpensaId = g.Key.Id,
                g.Key.FechaProcesamiento,
                g.Key.CodigoContrato,
                g.Key.CodigoConsorcio,
                TotalDeuda = g.Sum(x => x.ImportePrimerVencimiento),
                RegistrosProcesados = g.Count(),
                FechaVigencia = g.Key.FechaSegundoVencimiento ?? g.Key.FechaPrimerVencimiento
            })
            .OrderByDescending(x => x.FechaProcesamiento)
            .ToListAsync();

        var resultado = agrupado.Select(x =>
        {
            var estaVencida = x.FechaVigencia.Date < hoy;
            return new DeudaProcesadaItemDto
            {
                CargaExpensaId = x.CargaExpensaId,
                FechaProcesamiento = x.FechaProcesamiento,
                CodigoContrato = x.CodigoContrato,
                CodigoConsorcio = x.CodigoConsorcio,
                TotalDeuda = x.TotalDeuda,
                RegistrosProcesados = x.RegistrosProcesados,
                FechaVigencia = x.FechaVigencia,
                EstaVencida = estaVencida,
                Estado = estaVencida ? "Vencida" : "Vigente"
            };
        });

        if (!string.IsNullOrWhiteSpace(filterDto.Estado))
        {
            var estadoFiltro = filterDto.Estado.Trim();
            resultado = resultado.Where(r =>
                string.Equals(r.Estado, estadoFiltro, StringComparison.OrdinalIgnoreCase));
        }

        return resultado;
    }
}