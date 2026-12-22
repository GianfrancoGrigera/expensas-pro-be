using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using ExcelDataReader;
using ExpensasPro.Data.Data;
using ExpensasPro.Data.Entities;
using ExpensasPro.Data.Enums;
using ExpensasPro.Services.DTOs.Expensas;
using ExpensasPro.Services.Services.Email;
using ExpensasPro.Services.Services.Email.Interfaces;
using ExpensasPro.Services.Services.Interfaces;
using ExpensasPro.Services.Services.Pdf;
using ExpensasPro.Services.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace ExpensasPro.Services.Services;

public class CargaExpensasService : ICargaExpensasService
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IEmailService _emailService;

    private static readonly Regex NombreArchivoRegex =
        new(@"^(?<codigo>[^_]+)_(?<fecha>\d{12})$", RegexOptions.Compiled);

    private static readonly string[] LabelsEsperados =
    {
        "Administracion", "Consorcio", "Direccion",
        "Fecha 1er Vto.", "Fecha 2do Vto.", "Mail Respuesta", "Periodo"
    };

    private static readonly string[] HeadersEsperados =
    {
        "Consorcio", "Unidad", "Ubicacion", "Propietario",
        "Saldo 1er Vto.", "Saldo 2do Vto.", "email"
    };

    public CargaExpensasService(
        AppDbContext context,
        ICurrentUserService currentUser,
        IEmailService emailService)
    {
        _context = context;
        _currentUser = currentUser;
        _emailService = emailService;
    }

    public async Task<CargaExpensaResultDto> ProcesarAsync(
        int consorcioId,
        IFormFile archivo,
        bool esConvenioCuotas)
    {
        var errores = new List<string>();
        var usuarioId = _currentUser.UsuarioId
            ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");

        var consorcio = await _context.Consorcios
            .Include(c => c.Pedido)
            .ThenInclude(p => p.Contrato)
            .FirstOrDefaultAsync(c => c.Id == consorcioId);
        
        if (consorcio is null)
            return new CargaExpensaResultDto { Exito = false, Mensaje = "No se encontró el consorcio.", Errores = { "Consorcio inexistente." } };
        
        var contrato = consorcio.Pedido.Contrato;
        if (contrato != null && !contrato.Activo)
            throw new InvalidOperationException($"El Contrato se encuentra inactivo.");

        if (consorcio.Pedido.Estado != PedidoEstado.Activo)
            return new CargaExpensaResultDto { Exito = false, Mensaje = "El pedido asociado debe estar en estado Activo.", Errores = { "El pedido asociado al consorcio no se encuentra en estado Activo." } };
        
        var pedidoId = consorcio.PedidoId;
        var pedido = await _context.Pedidos
            .Include(x => x.Consorcios)
            .Where(x => x.Id == pedidoId)
            .FirstOrDefaultAsync();
        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        var nombreSinExt = Path.GetFileNameWithoutExtension(archivo.FileName);

        if (archivo.Length == 0)
            errores.Add("El archivo está vacío o no fue adjuntado.");
        else if (extension is not (".xlsx" or ".xls"))
            errores.Add("El archivo debe ser de formato Excel (.xlsx o .xls).");

        var yaProcesado = await _context.ArchivosPublicacion.AnyAsync(a => a.Nombre == archivo.FileName);
        if (yaProcesado)
            errores.Add($"El archivo '{nombreSinExt}' ya fue procesado previamente.");

        var match = NombreArchivoRegex.Match(nombreSinExt);
        if (!match.Success)
        {
            errores.Add("El nombre del archivo no cumple el formato CodigoDeContrato_aaaammddhhmm (ej: 1001_202406042200).");
        }
        else
        {
            var codigoContratoArchivo = match.Groups["codigo"].Value;
            if (!string.Equals(codigoContratoArchivo.ToString(), contrato.Codigo.ToString(), StringComparison.OrdinalIgnoreCase))
                errores.Add($"El archivo pertenece al contrato '{codigoContratoArchivo}', pero el consorcio corresponde al contrato '{contrato.Codigo}'.");

            if (!DateTime.TryParseExact(match.Groups["fecha"].Value, "yyyyMMddHHmm",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                errores.Add("La fecha/hora en el nombre del archivo no es válida (formato esperado: aaaammddhhmm).");
        }

        if (errores.Count > 0)
            return await FinalizarConErroresAsync(consorcio, usuarioId, archivo, errores);

        DataTable table;
        using (var stream = archivo.OpenReadStream())
        using (var reader = ExcelReaderFactory.CreateReader(stream))
        {
            var ds = reader.AsDataSet();
            table = ds.Tables[0];
        }

        // Validar labels C2:C8 y valores D2:D8
        if (table.Rows.Count < 12 || table.Columns.Count < 7)
        {
            errores.Add("El archivo no tiene la estructura mínima requerida (datos generales en C2:D8, cabecera en A11:G11 y datos desde fila 12).");
            return await FinalizarConErroresAsync(consorcio, usuarioId, archivo, errores);
        }

        for (int i = 0; i < LabelsEsperados.Length; i++)
        {
            var label = table.Rows[1 + i][2]?.ToString()?.Trim() ?? string.Empty;
            if (!string.Equals(label, LabelsEsperados[i], StringComparison.OrdinalIgnoreCase))
                errores.Add($"Etiqueta inválida en C{2 + i}: se esperaba '{LabelsEsperados[i]}' y se encontró '{label}'.");
        }

        var adminNombre = table.Rows[1][3]?.ToString()?.Trim() ?? string.Empty;
        var consorcioNombre = table.Rows[2][3]?.ToString()?.Trim() ?? string.Empty;
        var direccionConsorcio = table.Rows[3][3]?.ToString()?.Trim() ?? string.Empty;
        var fecha1Raw = table.Rows[4][3];
        var fecha2Raw = table.Rows[5][3];
        var mailRespuesta = table.Rows[6][3]?.ToString()?.Trim() ?? string.Empty;
        var periodo = table.Rows[7][3]?.ToString()?.Trim(); // Opcional

        if (string.IsNullOrWhiteSpace(adminNombre)) errores.Add("D2 (Administracion) es obligatorio.");
        if (string.IsNullOrWhiteSpace(consorcioNombre)) errores.Add("D3 (Consorcio) es obligatorio.");
        if (string.IsNullOrWhiteSpace(direccionConsorcio)) errores.Add("D4 (Direccion) es obligatorio.");
        if (string.IsNullOrWhiteSpace(mailRespuesta)) errores.Add("D7 (Mail Respuesta) es obligatorio.");
        
        var hoy = DateTime.Today;
        if (!TryParseFecha(fecha1Raw, out var fecha1))
            errores.Add("D5 (Fecha 1er Vto.) no es una fecha válida.");
        else if (fecha1.Date < hoy)
            errores.Add("D5 (Fecha 1er Vto.) no puede ser anterior a la fecha de procesamiento.");
        
        DateTime? fecha2 = null;
        var fecha2Texto = fecha2Raw?.ToString()?.Trim();

        if (!string.IsNullOrWhiteSpace(fecha2Texto))
        {
            if (!TryParseFecha(fecha2Raw, out var fecha2Parsed))
            {
                errores.Add("D6 (Fecha 2do Vto.) no es una fecha válida.");
            }
            else
            {
                if (fecha2Parsed.Date < hoy)
                    errores.Add("D6 (Fecha 2do Vto.) no puede ser anterior a la fecha de procesamiento.");

                if (fecha1 != default && fecha2Parsed.Date < fecha1.Date)
                    errores.Add("D6 (Fecha 2do Vto.) no puede ser anterior a la Fecha 1er Vto.");

                fecha2 = fecha2Parsed;
            }
        }

        // 5b. Validar cabecera A11:G11 (fila 11 = índice 10)
        for (int c = 0; c < HeadersEsperados.Length; c++)
        {
            var header = table.Rows[10][c]?.ToString()?.Trim() ?? string.Empty;
            if (!string.Equals(header.ToLower(), HeadersEsperados[c].ToLower(), StringComparison.OrdinalIgnoreCase))
                errores.Add($"Cabecera inválida en {(char)('A' + c)}11: se esperaba '{HeadersEsperados[c]}' y se encontró '{header}'.");
        }

        // 4 & 6. Validar filas de expensas desde fila 12 (índice 11)
        var codigosConsorciosValidos = pedido.Consorcios.Select(c => c.Codigo).ToList();
        
        var setCodigos = new HashSet<int>(codigosConsorciosValidos);

        var filasValidas = new List<(string CodConsorcio, string Unidad, string Ubicacion, string Propietario, decimal Saldo1, decimal Saldo2, string Email)>();

        for (int r = 11; r < table.Rows.Count; r++)
        {
            // Ignorar filas completamente vacías al final
            bool filaVacia = Enumerable.Range(0, 7).All(c => string.IsNullOrWhiteSpace(table.Rows[r][c]?.ToString()));
            if (filaVacia) continue;

            var numFila = r + 1;
            var codCons = table.Rows[r][0]?.ToString()?.Trim() ?? string.Empty;
            var unidad = table.Rows[r][1]?.ToString()?.Trim() ?? string.Empty;
            var ubicacion = table.Rows[r][2]?.ToString()?.Trim() ?? string.Empty;
            var propietario = table.Rows[r][3]?.ToString()?.Trim() ?? string.Empty;
            var saldo1Raw = table.Rows[r][4];
            var saldo2Raw = table.Rows[r][5];
            var emailProp = table.Rows[r][6]?.ToString()?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(codCons) || string.IsNullOrWhiteSpace(unidad) ||
                string.IsNullOrWhiteSpace(ubicacion) || string.IsNullOrWhiteSpace(propietario) ||
                saldo1Raw is null || string.IsNullOrWhiteSpace(saldo1Raw.ToString()) ||
                saldo2Raw is null || string.IsNullOrWhiteSpace(saldo2Raw.ToString()) ||
                string.IsNullOrWhiteSpace(emailProp))
            {
                errores.Add($"Fila {numFila}: todos los campos (A a G) son obligatorios.");
                continue;
            }

            if (!int.TryParse(codCons, out var codConsInt) || !setCodigos.Contains(codConsInt))
                errores.Add($"Fila {numFila}: el código de consorcio '{codCons}' no es válido para el contrato {contrato.Codigo}.");
            
            if (!TryParseDecimal(saldo1Raw, out var saldo1) || saldo1 <= 0)
                errores.Add($"Fila {numFila}: 'Saldo 1er Vto.' debe ser un importe mayor a cero.");

            if (!TryParseDecimal(saldo2Raw, out var saldo2) || saldo2 <= 0)
                errores.Add($"Fila {numFila}: 'Saldo 2do Vto.' debe ser un importe mayor a cero.");

            filasValidas.Add((codCons, unidad, ubicacion, propietario, saldo1, saldo2, emailProp));
        }

        if (filasValidas.Count == 0 && errores.Count == 0)
            errores.Add("El archivo no contiene filas de expensas para procesar.");

        if (errores.Count > 0)
            return await FinalizarConErroresAsync(consorcio, usuarioId, archivo, errores);

        var ahora = DateTime.Now;
        
        // Guardar carga + expensas + generar PDFs + subir a la nube
        var archivoPublicacion = new ArchivoPublicacion()
        {
            Nombre = archivo.FileName,
            FechaProcesamiento = ahora,
            UsuarioAdministrativoId = usuarioId
        };

        await _context.ArchivosPublicacion.AddAsync(archivoPublicacion);
        await _context.SaveChangesAsync();

        foreach (var f in filasValidas)
        {
            await _context.Expensas.AddAsync(new Expensa
            {
                ConsorcioId = consorcio.Id,
                ContratoId = contrato.Id,
                ArchivoPublicacionId = archivoPublicacion.Id,
                FechaCreacion = ahora,
                FechaActualizacion = ahora,
                CodigoUnidadFuncional = Convert.ToInt32(f.Unidad),
                Periodo = periodo,
                NombreUsuarioFinal = f.Propietario,
                EmailUsuarioFinal = f.Email,
                Ubicacion = f.Ubicacion,
                FechaPrimerVencimiento = fecha1,
                FechaSegundoVencimiento = fecha2,
                ImportePrimerVencimiento = f.Saldo1,
                ImporteSegundoVencimiento = f.Saldo2,
                CodigoPago = CodigoPagoGenerator.Generar(Convert.ToInt32(contrato.Codigo), consorcio.Codigo, Convert.ToInt32(f.Unidad))
            });
        }

        await _context.SaveChangesAsync();

        await SendBoletasToAdministratorAsync(archivoPublicacion.Id);

        return new CargaExpensaResultDto
        {
            Exito = true,
            CargaExpensaId = archivoPublicacion.Id,
            CantidadProcesada = filasValidas.Count,
            Mensaje = $"Se procesaron {filasValidas.Count} expensas y se generaron las boletas correctamente."
        };
    }

    private async Task SendBoletasToAdministratorAsync(int archivoPublicacionId)
    {
        var archivoPublicacion = await _context.ArchivosPublicacion.FirstOrDefaultAsync(c => c.Id == archivoPublicacionId)
                                 ?? throw new InvalidOperationException("No se encontró la carga de expensas.");

        var expensas = await _context.Expensas
            .Include(e => e.Consorcio)
            .Where(e => e.ArchivoPublicacionId == archivoPublicacionId)
            .ToListAsync();
        
        var contrato = await _context.Contratos.FirstOrDefaultAsync(c => c.Id == expensas[0].ContratoId)
                       ?? throw new InvalidOperationException("No se encontró el contrato asociado.");
        
        var consorcio = expensas[0].Consorcio;

        var boletasData = new List<BoletaPdfData>();

        foreach (var exp in expensas)
        {
            var pdfData = new BoletaPdfData
            {
                AdministracionNombre = contrato.Denominacion,
                AdministracionDomicilio = contrato.Domicilio,
                AdministracionTelefono = contrato.Telefono ?? "-",
                AdministracionEmail = contrato.EmailAdministrador,
                ConsorcioNombre = exp.Consorcio.Denominacion,
                ConsorcioDomicilio = exp.Consorcio?.Domicilio ?? "-",
                Propietario = exp.NombreUsuarioFinal ?? "-",
                Ubicacion = exp.Ubicacion ?? "-",
                CodigoInterno = $"{exp.Consorcio?.Codigo}-{exp.CodigoUnidadFuncional}",
                Periodo = exp.Periodo,
                FechaPrimerVto = exp.FechaPrimerVencimiento,
                SaldoPrimerVto = exp.ImportePrimerVencimiento,
                FechaSegundoVto = exp.FechaSegundoVencimiento,
                SaldoSegundoVto = exp.ImporteSegundoVencimiento,
                EfectivoActivo = contrato.MedioPagoEfectivo,
                DomicilioPuntoPago = contrato.DomicilioPuntoPago,
                TransferenciaActiva = contrato.MedioPagoTransferencia,
                CbuContrato = contrato.Cbu,
                CbuConsorcio = exp.Consorcio?.Cbu,
                CuitCbuConsorcio = exp.Consorcio?.CbuCuit,
                CodigoDePago = exp.CodigoPago
            };

            boletasData.Add(pdfData);
        }
        
        if (boletasData.Count > 0 && !string.IsNullOrWhiteSpace(contrato.EmailAdministrador))
        {
            var consolidadoBytes = BoletaPdfGenerator.GenerarConsolidado(boletasData);

            var emailTemplate = EmailTemplates.BoletasAdministrador(
                contrato.Denominacion.ToUpper(),
                consorcio.Denominacion,
                expensas[0].Periodo,
                archivoPublicacion.Nombre,
                expensas.Count()
            );
                
            await _emailService.SendAsync(new EmailMessage
            {
                To = new List<string> { contrato.EmailAdministrador },
                Subject = $"Boletas consolidadas - {archivoPublicacion.Nombre}",
                Body = emailTemplate,
                IsHtml = true,
                Attachments = new List<EmailAttachment>
                {
                    new()
                    {
                        FileName = $"Consolidado_{Path.GetFileNameWithoutExtension(archivoPublicacion.Nombre)}.pdf",
                        Content = consolidadoBytes,
                        ContentType = "application/pdf"
                    }
                }
            });
        }
    }

    public async Task EnviarBoletasAsync(int archivoPublicacionId)
    {
        var archivoPublicacion = await _context.ArchivosPublicacion.FirstOrDefaultAsync(c => c.Id == archivoPublicacionId)
            ?? throw new InvalidOperationException("No se encontró la carga de expensas.");

        var expensas = await _context.Expensas
            .Include(e => e.Consorcio)
            .Where(e => e.ArchivoPublicacionId == archivoPublicacionId)
            .ToListAsync();

        var contrato = await _context.Contratos.FirstOrDefaultAsync(c => c.Id == expensas[0].ContratoId)
            ?? throw new InvalidOperationException("No se encontró el contrato asociado.");

        foreach (var exp in expensas)
        {
            var pdfData = new BoletaPdfData
            {
                AdministracionNombre = contrato.Denominacion,
                AdministracionDomicilio = contrato.Domicilio,
                AdministracionTelefono = contrato.Telefono ?? "-",
                AdministracionEmail = contrato.EmailAdministrador,
                ConsorcioNombre = exp.Consorcio.Denominacion,
                ConsorcioDomicilio = exp.Consorcio?.Domicilio ?? "-",
                Propietario = exp.NombreUsuarioFinal ?? "-",
                Ubicacion = exp.Ubicacion ?? "-",
                CodigoInterno = $"{exp.Consorcio?.Codigo}-{exp.CodigoUnidadFuncional}",
                Periodo = exp.Periodo,
                FechaPrimerVto = exp.FechaPrimerVencimiento,
                SaldoPrimerVto = exp.ImportePrimerVencimiento,
                FechaSegundoVto = exp.FechaSegundoVencimiento,
                SaldoSegundoVto = exp.ImporteSegundoVencimiento,
                EfectivoActivo = contrato.MedioPagoEfectivo,
                DomicilioPuntoPago = contrato.DomicilioPuntoPago,
                TransferenciaActiva = contrato.MedioPagoTransferencia,
                CbuContrato = contrato.Cbu,
                CbuConsorcio = exp.Consorcio?.Cbu,
                CuitCbuConsorcio = exp.Consorcio?.CbuCuit
            };

            if (string.IsNullOrWhiteSpace(exp.EmailUsuarioFinal))
                continue;

            var pdfBytes = BoletaPdfGenerator.GenerarBoletaIndividual(pdfData);
            
            var emailTemplate = EmailTemplates.BoletaUsuario(
                exp.NombreUsuarioFinal,
                exp.Consorcio.Denominacion,
                exp.Periodo,
                exp.Ubicacion,
                exp.CodigoUnidadFuncional.ToString("D5"),
                exp.CodigoPago,
                $"Boleta_{exp.CodigoUnidadFuncional:00000}.pdf",
                exp.FechaPrimerVencimiento,
                exp.ImportePrimerVencimiento,
                exp.FechaSegundoVencimiento,
                exp.ImporteSegundoVencimiento
            );
                
            await _emailService.SendAsync(new EmailMessage
            {
                To = new List<string> { exp.EmailUsuarioFinal },
                Subject = $"Boleta de Expensas - Unidad {exp.CodigoUnidadFuncional:00000}" +
                          (string.IsNullOrWhiteSpace(exp.Periodo) ? "" : $" ({exp.Periodo})"),
                Body = emailTemplate,
                IsHtml = true,
                Attachments = new List<EmailAttachment>
                {
                    new()
                    {
                        FileName = $"Boleta_{exp.CodigoUnidadFuncional:00000}.pdf",
                        Content = pdfBytes,
                        ContentType = "application/pdf"
                    }
                }
            });
        }

        await _context.SaveChangesAsync();
    }
    private async Task<CargaExpensaResultDto> FinalizarConErroresAsync(
        Consorcio consorcio, int usuarioId, IFormFile archivo, List<string> errores)
    {
        var usuarioAdmin = await _context.Users.FirstOrDefaultAsync(u => u.Id == usuarioId);
        var destinatarios = new List<string>();
        if (!string.IsNullOrWhiteSpace(usuarioAdmin?.Email)) destinatarios.Add(usuarioAdmin.Email);
        if (!string.IsNullOrWhiteSpace(consorcio.Pedido.Contrato?.EmailAdministrador)) destinatarios.Add(consorcio.Pedido.Contrato.EmailAdministrador);

        var attachments = new List<EmailAttachment>();
        
        if (archivo.Length > 0)
        {
            using var ms = new MemoryStream();
            await archivo.CopyToAsync(ms);

            var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
            var contentType = extension == ".xls"
                ? "application/vnd.ms-excel"
                : "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            attachments.Add(new EmailAttachment
            {
                FileName = archivo.FileName,
                Content = ms.ToArray(),
                ContentType = contentType
            });
        }
        
        if (destinatarios.Count > 0)
        {
            var emailTemplate = EmailTemplates.ErroresProcesamientoArchivo(
                archivo.FileName,
                errores
            );
                
            await _emailService.SendAsync(new EmailMessage
            {
                To = destinatarios.Distinct().ToList(),
                Subject = $"Errores en carga de expensas - {archivo.FileName}",
                Body = emailTemplate,
                IsHtml = true,
                Attachments = attachments
            });
        }

        return new CargaExpensaResultDto
        {
            Exito = false,
            Mensaje = "El archivo contiene errores de validación.",
            Errores = errores
        };
    }

    private static bool TryParseFecha(object? raw, out DateTime fecha)
    {
        if (raw is DateTime dt) { fecha = dt; return true; }
        return DateTime.TryParse(raw?.ToString(), new CultureInfo("es-AR"), DateTimeStyles.None, out fecha);
    }

    private static bool TryParseDecimal(object? raw, out decimal valor)
    {
        if (raw is double d) { valor = Convert.ToDecimal(d); return true; }
        if (raw is decimal m) { valor = m; return true; }
        return decimal.TryParse(raw?.ToString(), NumberStyles.Any, new CultureInfo("es-AR"), out valor);
    }
}