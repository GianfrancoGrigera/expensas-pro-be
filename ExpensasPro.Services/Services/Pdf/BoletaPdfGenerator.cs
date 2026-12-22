using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ExpensasPro.Services.Services.Pdf;

public class BoletaPdfData
{
    // Administración / Contrato
    public string AdministracionNombre { get; set; } = string.Empty;
    public string AdministracionDomicilio { get; set; } = string.Empty;
    public string AdministracionTelefono { get; set; } = string.Empty;
    public string AdministracionEmail { get; set; } = string.Empty;

    // Consorcio y Expensa
    public string ConsorcioNombre { get; set; } = string.Empty;
    public string ConsorcioDomicilio { get; set; } = string.Empty;
    public string Propietario { get; set; } = string.Empty;
    public string Ubicacion { get; set; } = string.Empty;
    public string CodigoInterno { get; set; } = string.Empty;
    public string? Periodo { get; set; }
    public string CodigoDePago { get; set; } = string.Empty;

    // Vencimientos e importes
    public DateTime FechaPrimerVto { get; set; }
    public decimal SaldoPrimerVto { get; set; }
    public DateTime? FechaSegundoVto { get; set; }
    public decimal? SaldoSegundoVto { get; set; }

    // Medios de pago condicionales
    public bool EfectivoActivo { get; set; }
    public string? DomicilioPuntoPago { get; set; }

    public bool TransferenciaActiva { get; set; }
    public string? CbuContrato { get; set; }

    public string? CbuConsorcio { get; set; }
    public string? CuitCbuConsorcio { get; set; }
}

public static class BoletaPdfGenerator
{
    private static readonly string BrandBlue = "#1A4D8F";
    private static readonly string LabelBlue = "#2C5E9E";

    public static byte[] GenerarBoletaIndividual(BoletaPdfData data)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A5.Landscape());
                page.Margin(18);
                page.DefaultTextStyle(x => x.FontSize(9).FontColor(Colors.Grey.Darken4));

                page.Content().Element(c => ComposeBoleta(c, data));
            });
        }).GeneratePdf();
    }

    public static byte[] GenerarConsolidado(IEnumerable<BoletaPdfData> boletas)
    {
        var lista = boletas.ToList();
        return Document.Create(container =>
        {
            foreach (var data in lista)
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A5.Landscape());
                    page.Margin(18);
                    page.DefaultTextStyle(x => x.FontSize(9).FontColor(Colors.Grey.Darken4));

                    page.Content().Element(c => ComposeBoleta(c, data));
                });
            }
        }).GeneratePdf();
    }

    private static void ComposeBoleta(IContainer container, BoletaPdfData data)
    {
        container.Border(1.5f).BorderColor(BrandBlue).Column(col =>
        {
            // Encabezado azul
            col.Item()
               .Background(BrandBlue)
               .PaddingVertical(8)
               .PaddingHorizontal(14)
               .AlignCenter()
               .Text("BOLETA DE PAGO PARA COBRANZA DE EXPENSAS")
               .FontSize(14).Bold().FontColor(Colors.White);

            // Bloque Administración
            col.Item().PaddingHorizontal(14).PaddingTop(8).PaddingBottom(6).Column(adm =>
            {
                AddRow(adm, "ADMINISTRACIÓN:", data.AdministracionNombre, boldValue: true);
                AddRow(adm, "DOMICILIO:", data.AdministracionDomicilio);
                AddRow(adm, "TELÉFONO:", data.AdministracionTelefono);
                AddRow(adm, "EMAIL:", data.AdministracionEmail);
            });

            col.Item().LineHorizontal(0.8f).LineColor(Colors.Grey.Lighten1);

            // Bloque Consorcio + Vencimientos
            col.Item().PaddingHorizontal(14).PaddingVertical(8).Row(row =>
            {
                row.RelativeItem(3).Column(left =>
                {
                    AddRow(left, "CONSORCIO:", data.ConsorcioNombre, boldValue: true);
                    AddRow(left, "DOMICILIO:", data.ConsorcioDomicilio);
                    AddRow(left, "PROPIETARIO:", data.Propietario, boldValue: true);
                    AddRow(left, "UBICACIÓN:", data.Ubicacion);
                    AddRow(left, "CÓDIGO INTERNO:", data.CodigoInterno);
                    if (!string.IsNullOrWhiteSpace(data.Periodo))
                        AddRow(left, "PERÍODO:", data.Periodo);
                });

                row.ConstantItem(14);

                row.RelativeItem(1.6f)
                   .Border(1).BorderColor(Colors.Grey.Lighten2)
                   .Background(Colors.Grey.Lighten4)
                   .Padding(8)
                   .AlignMiddle()
                   .Column(vto =>
                   {
                       vto.Item().Text("1er VENCIMIENTO").FontSize(7.5f).Bold().FontColor(LabelBlue);
                       vto.Item().Text($"{data.FechaPrimerVto:dd/MM/yyyy}   $ {data.SaldoPrimerVto:N2}")
                          .FontSize(10.5f).Bold();

                       if (data.FechaSegundoVto.HasValue)
                       {
                           vto.Item().PaddingTop(6).Text("2do VENCIMIENTO").FontSize(7.5f).Bold().FontColor(LabelBlue);
                           vto.Item().Text($"{data.FechaSegundoVto.Value:dd/MM/yyyy}   $ {data.SaldoSegundoVto:N2}")
                               .FontSize(10f).SemiBold();
                       }
                   });
            });

            col.Item().LineHorizontal(0.8f).LineColor(Colors.Grey.Lighten1);
            
            // Código de Pago
            if (!string.IsNullOrWhiteSpace(data.CodigoDePago))
            {
                col.Item()
                    .Background(Colors.Blue.Lighten5)
                    .BorderBottom(0.8f).BorderColor(Colors.Grey.Lighten1)
                    .PaddingVertical(6)
                    .PaddingHorizontal(14)
                    .AlignCenter()
                    .Text(txt =>
                    {
                        txt.Span("CÓDIGO DE PAGO: ").FontSize(9.5f).SemiBold().FontColor(BrandBlue);
                        txt.Span(data.CodigoDePago).FontSize(10.5f).Bold().FontColor(Colors.Grey.Darken4);
                    });
            }

            // Bloque Datos de Pago condicionales
            col.Item().PaddingHorizontal(14).PaddingVertical(8).Column(pagos =>
            {
                pagos.Item().Text("MEDIOS Y DATOS DE PAGO HABILITADOS")
                     .FontSize(8.5f).Bold().FontColor(BrandBlue);

                pagos.Item().PaddingTop(4).Column(detalle =>
                {
                    if (data.EfectivoActivo && !string.IsNullOrWhiteSpace(data.DomicilioPuntoPago))
                    {
                        detalle.Item().Text(txt =>
                        {
                            txt.Span("• Efectivo (Punto de pago): ").Bold().FontSize(8.5f);
                            txt.Span(data.DomicilioPuntoPago).FontSize(8.5f);
                        });
                    }

                    if (data.TransferenciaActiva && !string.IsNullOrWhiteSpace(data.CbuContrato))
                    {
                        detalle.Item().PaddingTop(2).Text(txt =>
                        {
                            txt.Span("• Transferencia Bancaria (CBU Contrato): ").Bold().FontSize(8.5f);
                            txt.Span(data.CbuContrato).FontSize(8.5f);
                        });
                    }

                    if (!string.IsNullOrWhiteSpace(data.CbuConsorcio) || !string.IsNullOrWhiteSpace(data.CuitCbuConsorcio))
                    {
                        detalle.Item().PaddingTop(2).Text(txt =>
                        {
                            txt.Span("• Cuenta Consorcio: ").Bold().FontSize(8.5f);
                            var partes = new List<string>();
                            if (!string.IsNullOrWhiteSpace(data.CbuConsorcio))
                                partes.Add($"CBU: {data.CbuConsorcio}");
                            if (!string.IsNullOrWhiteSpace(data.CuitCbuConsorcio))
                                partes.Add($"CUIT: {data.CuitCbuConsorcio}");
                            txt.Span(string.Join("  |  ", partes)).FontSize(8.5f);
                        });
                    }
                });
            });

            // Leyenda final
            col.Item().ExtendVertical().AlignBottom()
               .Background(Colors.Grey.Lighten4)
               .BorderTop(0.8f).BorderColor(Colors.Grey.Lighten1)
               .PaddingVertical(6).PaddingHorizontal(14)
               .AlignCenter()
               .Text("En caso de requerir otras formas de pago o ante cualquier consulta, comuníquese con la administración.")
               .FontSize(7.5f).Italic().FontColor(Colors.Grey.Darken2);
        });
    }

    private static void AddRow(ColumnDescriptor col, string label, string value, bool boldValue = false)
    {
        col.Item().PaddingBottom(1.5f).Row(r =>
        {
            r.ConstantItem(105).AlignRight().PaddingRight(6)
             .Text(label).FontSize(8.5f).FontColor(LabelBlue);

            var span = r.RelativeItem().Text(value ?? string.Empty).FontSize(9f);
            if (boldValue) span.Bold();
        });
    }
}