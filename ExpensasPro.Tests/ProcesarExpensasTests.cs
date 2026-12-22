using System.Text;
using ClosedXML.Excel;
using ExpensasPro.Data;
using ExpensasPro.Data.Data;
using ExpensasPro.Data.Entities;
using ExpensasPro.Data.Enums;
using ExpensasPro.Services.Services;
using ExpensasPro.Services.Services.Email.Interfaces;
using ExpensasPro.Services.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace ExpensasPro.Tests;

public class ProcesarExpensasTests
{
    public ProcesarExpensasTests()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    // ---------- HELPERS ----------

    private static AppDbContext CrearContexto()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static async Task<(AppDbContext Context, Consorcio Consorcio)> SembrarDatosBaseAsync(
        PedidoEstado estado = PedidoEstado.Activo,
        int codigoContrato = 1001,
        int codigoConsorcio = 10)
    {
        var ctx = CrearContexto();

        var contrato = new Contrato { Codigo = codigoContrato };
        var pedido = new Pedido { Estado = estado, Contrato = contrato };
        var consorcio = new Consorcio { Codigo = codigoConsorcio, Pedido = pedido };

        ctx.Contratos.Add(contrato);
        ctx.Pedidos.Add(pedido);
        ctx.Consorcios.Add(consorcio);
        await ctx.SaveChangesAsync();

        return (ctx, consorcio);
    }

    private static IFormFile CrearExcelEnMemoria(
        string nombreArchivo,
        DateTime? fecha1 = null,
        string? fecha2 = "20/01/2027",
        string? periodo = "12/2026",
        string labelC2 = "Administracion",
        string headerG11 = "email",
        int filasDatos = 1,
        string codConsorcioFila = "10",
        decimal saldo1 = 15000.50m,
        decimal saldo2 = 16500.00m,
        bool dejarCamposDVacios = false,
        bool soloEstructuraMinimaIncompleta = false,
        bool filaConCampoVacio = false,
        bool agregarFila12Vacia = false)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Expensas");

        if (soloEstructuraMinimaIncompleta)
        {
            ws.Cell("A1").Value = "Incompleto";
            using var msCorto = new MemoryStream();
            wb.SaveAs(msCorto);
            return new FormFile(new MemoryStream(msCorto.ToArray()), 0, msCorto.Length, "archivo", nombreArchivo);
        }

        // Labels C2:C8
        ws.Cell("C2").Value = labelC2;
        ws.Cell("C3").Value = "Consorcio";
        ws.Cell("C4").Value = "Direccion";
        ws.Cell("C5").Value = "Fecha 1er Vto.";
        ws.Cell("C6").Value = "Fecha 2do Vto.";
        ws.Cell("C7").Value = "Mail Respuesta";
        ws.Cell("C8").Value = "Periodo";

        // Valores D2:D8
        ws.Cell("D2").Value = dejarCamposDVacios ? "" : "Admin Test";
        ws.Cell("D3").Value = dejarCamposDVacios ? "" : "Consorcio Central";
        ws.Cell("D4").Value = dejarCamposDVacios ? "" : "San Martin 123";
        ws.Cell("D5").Value = (fecha1 ?? DateTime.Today.AddDays(15)).ToString("dd/MM/yyyy");
        ws.Cell("D6").Value = fecha2 ?? "";
        ws.Cell("D7").Value = dejarCamposDVacios ? "" : "admin@test.com";
        ws.Cell("D8").Value = periodo ?? "";

        // Cabecera A11:G11
        ws.Cell("A11").Value = "Consorcio";
        ws.Cell("B11").Value = "Unidad";
        ws.Cell("C11").Value = "Ubicacion";
        ws.Cell("D11").Value = "Propietario";
        ws.Cell("E11").Value = "Saldo 1er Vto.";
        ws.Cell("F11").Value = "Saldo 2do Vto.";
        ws.Cell("G11").Value = headerG11;

        // Filas desde fila 12
        for (int i = 0; i < filasDatos; i++)
        {
            var r = 12 + i;
            ws.Cell(r, 1).Value = codConsorcioFila;
            ws.Cell(r, 2).Value = i + 1;
            ws.Cell(r, 3).Value = $"Piso {i + 1}";
            ws.Cell(r, 4).Value = $"Propietario {i + 1}";
            ws.Cell(r, 5).Value = saldo1;
            ws.Cell(r, 6).Value = saldo2;
            ws.Cell(r, 7).Value = filaConCampoVacio ? "" : $"prop{i + 1}@test.com";
        }
        
        if (agregarFila12Vacia)
            ws.Cell(12, 1).Value = " ";

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        var bytes = ms.ToArray();
        return new FormFile(new MemoryStream(bytes), 0, bytes.Length, "archivo", nombreArchivo);
    }

    private static IFormFile CrearArchivoCrudo(string nombreArchivo, byte[] contenido)
        => new FormFile(new MemoryStream(contenido), 0, contenido.Length, "archivo", nombreArchivo);

    // TODO: Reemplazá TuExpensaService y las interfaces por los nombres reales de tu constructor
    private static CargaExpensasService CrearSut(AppDbContext ctx, int? usuarioId = 1)
    {
        var currentUserMock = new Mock<ICurrentUserService>();
        currentUserMock.SetupGet(x => x.UsuarioId).Returns(usuarioId);

        var emailMock = new Mock<IEmailService>();

        return new CargaExpensasService(ctx, currentUserMock.Object, emailMock.Object);
    }

    // ---------- CAJA BLANCA (CB) ----------

    [Fact] // CB-01
    public async Task CB01_SinUsuarioAutenticado_LanzaUnauthorizedAccessException()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync();
        var sut = CrearSut(ctx, usuarioId: null);
        var archivo = CrearExcelEnMemoria("1001_202612221030.xlsx");

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            sut.ProcesarAsync(consorcio.Id, archivo, false));
    }

    [Fact] // CB-02
    public async Task CB02_ConsorcioInexistente_RetornaError()
    {
        var (ctx, _) = await SembrarDatosBaseAsync();
        var sut = CrearSut(ctx);
        var archivo = CrearExcelEnMemoria("1001_202612221030.xlsx");

        var res = await sut.ProcesarAsync(9999, archivo, false);

        Assert.False(res.Exito);
        Assert.Contains("Consorcio inexistente.", res.Errores);
    }

    [Theory] // CB-03
    [InlineData(PedidoEstado.Pendiente)]
    [InlineData(PedidoEstado.Cancelado)]
    [InlineData(PedidoEstado.Inactivo)]
    public async Task CB03_PedidoNoActivo_RetornaError(PedidoEstado estado)
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync(estado: estado);
        var sut = CrearSut(ctx);
        var archivo = CrearExcelEnMemoria("1001_202612221030.xlsx");

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.False(res.Exito);
        Assert.Contains(res.Errores, e => e.Contains("estado Activo"));
    }

    [Fact] // CB-04 / CN-08
    public async Task CB04_CN08_ArchivoVacio_RetornaError()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync();
        var sut = CrearSut(ctx);
        var archivo = CrearArchivoCrudo("1001_202612221030.xlsx", Array.Empty<byte>());

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.False(res.Exito);
        Assert.Contains(res.Errores, e => e.Contains("vacío"));
    }

    [Fact] // CB-05 / CN-03
    public async Task CB05_CN03_ExtensionInvalida_RetornaError()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync();
        var sut = CrearSut(ctx);
        var archivo = CrearArchivoCrudo("1001_202612221030.pdf", new byte[] { 1, 2, 3 });

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.False(res.Exito);
        Assert.Contains(res.Errores, e => e.Contains("formato Excel"));
    }

    [Fact] // CB-06 / CN-04
    public async Task CB06_CN04_ArchivoYaProcesado_RetornaError()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync();
        ctx.ArchivosPublicacion.Add(new ArchivoPublicacion
        {
            Nombre = "1001_202612221030.xlsx",
            FechaProcesamiento = DateTime.Now,
            UsuarioAdministrativoId = 1
        });
        await ctx.SaveChangesAsync();

        var sut = CrearSut(ctx);
        var archivo = CrearExcelEnMemoria("1001_202612221030.xlsx");

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.False(res.Exito);
        Assert.Contains(res.Errores, e => e.Contains("ya fue procesado"));
    }

    [Fact] // CB-07 / CN-05
    public async Task CB07_CN05_NombreSinFormatoRegex_RetornaError()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync();
        var sut = CrearSut(ctx);
        var archivo = CrearExcelEnMemoria("1001202612221030.xlsx");

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.False(res.Exito);
        Assert.Contains(res.Errores, e => e.Contains("CodigoDeContrato_aaaammddhhmm"));
    }

    [Fact] // CB-08 / CN-06
    public async Task CB08_CN06_ContratoDistintoYFechaInvalida_AcumulaAmbosErrores()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync(codigoContrato: 1001);
        var sut = CrearSut(ctx);
        var archivo = CrearExcelEnMemoria("9999_202699999999.xlsx");

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.False(res.Exito);
        Assert.Contains(res.Errores, e => e.Contains("pertenece al contrato"));
        Assert.Contains(res.Errores, e => e.Contains("fecha/hora en el nombre"));
    }

    [Fact] // CB-09 / CN-09a
    public async Task CB09_CN09a_EstructuraMenorA12Filas_RetornaError()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync();
        var sut = CrearSut(ctx);
        var archivo = CrearExcelEnMemoria("1001_202612221030.xlsx", soloEstructuraMinimaIncompleta: true);

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.False(res.Exito);
        Assert.Contains(res.Errores, e => e.Contains("estructura mínima"));
    }

    [Fact] // CB-10
    public async Task CB10_LabelsYObligatoriosInvalidos_AcumulaErrores()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync();
        var sut = CrearSut(ctx);
        var archivo = CrearExcelEnMemoria(
            "1001_202612221030.xlsx",
            labelC2: "OtraCosa",
            dejarCamposDVacios: true);

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.False(res.Exito);
        Assert.Contains(res.Errores, e => e.Contains("Etiqueta inválida en C2"));
        Assert.Contains(res.Errores, e => e.Contains("D2 (Administracion)"));
    }

    [Fact] // CB-12
    public async Task CB12_CabeceraInvalida_RetornaError()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync();
        var sut = CrearSut(ctx);
        var archivo = CrearExcelEnMemoria("1001_202612221030.xlsx", headerG11: "correo");

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.False(res.Exito);
        Assert.Contains(res.Errores, e => e.Contains("Cabecera inválida en G11"));
    }

    [Fact] // CB-13 / CN-07
    public async Task CB13_CN07_FilaIncompletaOCodigoYSaldosInvalidos_RetornaErrores()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync(codigoConsorcio: 10);
        var sut = CrearSut(ctx);
        var archivo = CrearExcelEnMemoria(
            "1001_202612221030.xlsx",
            codConsorcioFila: "999",
            saldo1: 0,
            saldo2: -5);

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.False(res.Exito);
        Assert.Contains(res.Errores, e => e.Contains("código de consorcio '999'"));
        Assert.Contains(res.Errores, e => e.Contains("Saldo 1er Vto."));
        Assert.Contains(res.Errores, e => e.Contains("Saldo 2do Vto."));
        Assert.Empty(ctx.Expensas);
    }

    [Fact] // CB-14
    public async Task CB14_SinFilasDeExpensas_RetornaError()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync();
        var sut = CrearSut(ctx);
        var archivo = CrearExcelEnMemoria("1001_202612221030.xlsx", filasDatos: 0, agregarFila12Vacia: true);

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.False(res.Exito);
        Assert.Contains(res.Errores, e => e.Contains("no contiene filas"));
    }

    // ---------- CAJA NEGRA (CN) ----------

    [Fact] // CB-15 / CN-01
    public async Task CN01_ArchivoValidoCon2Filas_ProcesaYPersiste()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync();
        var sut = CrearSut(ctx);
        var archivo = CrearExcelEnMemoria("1001_202612221030.xlsx", filasDatos: 2);

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.True(res.Exito);
        Assert.Equal(2, res.CantidadProcesada);
        Assert.Equal(2, await ctx.Expensas.CountAsync());
    }

    [Fact] // CN-02
    public async Task CN02_SinSegundoVencimientoNiPeriodo_ProcesaConNull()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync();
        var sut = CrearSut(ctx);
        var archivo = CrearExcelEnMemoria("1001_202612221030.xlsx", fecha2: "", periodo: "");

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.True(res.Exito);
        var expensa = await ctx.Expensas.FirstAsync();
        Assert.Null(expensa.FechaSegundoVencimiento);
    }

    [Fact] // CN-09b
    public async Task CN09b_Exactamente12Filas_ProcesaUnaExpensa()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync();
        var sut = CrearSut(ctx);
        var archivo = CrearExcelEnMemoria("1001_202612221030.xlsx", filasDatos: 1);

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.True(res.Exito);
        Assert.Equal(1, res.CantidadProcesada);
    }

    [Fact] // CB-11 / CN-10a
    public async Task CN10a_Fecha1Ayer_RetornaError()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync();
        var sut = CrearSut(ctx);
        var archivo = CrearExcelEnMemoria("1001_202612221030.xlsx", fecha1: DateTime.Today.AddDays(-1), fecha2: "");

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.False(res.Exito);
        Assert.Contains(res.Errores, e => e.Contains("anterior a la fecha de procesamiento"));
    }

    [Fact] // CN-10b
    public async Task CN10b_Fecha1Hoy_EsAceptada()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync();
        var sut = CrearSut(ctx);
        var archivo = CrearExcelEnMemoria("1001_202612221030.xlsx", fecha1: DateTime.Today, fecha2: "");

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.True(res.Exito);
    }

    [Fact] // CN-11a
    public async Task CN11a_Fecha2AnteriorAFecha1_RetornaError()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync();
        var sut = CrearSut(ctx);
        var fecha1 = DateTime.Today.AddDays(10);
        var archivo = CrearExcelEnMemoria(
            "1001_202612221030.xlsx",
            fecha1: fecha1,
            fecha2: fecha1.AddDays(-1).ToString("dd/MM/yyyy"));

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.False(res.Exito);
        Assert.Contains(res.Errores, e => e.Contains("anterior a la Fecha 1er Vto."));
    }

    [Fact] // CN-11b
    public async Task CN11b_Fecha2IgualAFecha1_EsAceptada()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync();
        var sut = CrearSut(ctx);
        var fecha1 = DateTime.Today.AddDays(10);
        var archivo = CrearExcelEnMemoria(
            "1001_202612221030.xlsx",
            fecha1: fecha1,
            fecha2: fecha1.ToString("dd/MM/yyyy"));

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.True(res.Exito);
    }

    [Theory] // CN-12a
    [InlineData(0)]
    [InlineData(-100)]
    public async Task CN12a_SaldoMenorOIgualACero_RetornaError(decimal saldoInvalido)
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync();
        var sut = CrearSut(ctx);
        var archivo = CrearExcelEnMemoria("1001_202612221030.xlsx", saldo1: saldoInvalido);

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.False(res.Exito);
        Assert.Contains(res.Errores, e => e.Contains("mayor a cero"));
    }

    [Fact] // CN-12b
    public async Task CN12b_SaldoMinimoValido_EsAceptado()
    {
        var (ctx, consorcio) = await SembrarDatosBaseAsync();
        var sut = CrearSut(ctx);
        var archivo = CrearExcelEnMemoria("1001_202612221030.xlsx", saldo1: 0.01m, saldo2: 0.01m);

        var res = await sut.ProcesarAsync(consorcio.Id, archivo, false);

        Assert.True(res.Exito);
    }
}