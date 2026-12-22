using ExpensasPro.Data.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace ExpensasPro.Services.Services;

public class AnexoPdfGenerator
{
    public byte[] Generar(Pedido pedido)
    {
        var contrato = pedido.Contrato;
        var ciudadContrato = contrato.Ciudad;
        var consorcios = pedido.Consorcios.OrderBy(c => c.Codigo).ToList();
        var totalUnidades = consorcios.Sum(c => c.UnidadesFuncionales ?? 0);

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(22);
                page.DefaultTextStyle(x => x.FontSize(8).FontFamily("Lato"));

                // ================= HEADER =================
                page.Header().Column(col =>
                {
                    col.Item()
                       .PaddingBottom(6)
                       .AlignCenter()
                       .Text("ANEXO II: DATOS DEL ADMINISTRADOR Y CONSORCIOS")
                       .FontSize(12)
                       .Bold();

                    // Grilla de 3 columnas con los datos del Contrato y Pedido
                    col.Item().Border(1).BorderColor(Colors.Black).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.1f);
                            columns.RelativeColumn(0.9f);
                        });

                        // Fila 1
                        AddDataCell(table, "ENTIDAD:", contrato.Denominacion);
                        AddDataCell(table, "DOMICILIO:", contrato.Domicilio);
                        AddDataCell(table, "LOCALIDAD:", ciudadContrato?.Nombre ?? "-");

                        // Fila 2
                        AddDataCell(table, "TELEFONOS:", contrato.Telefono);
                        AddDataCell(table, "PROVINCIA:", ciudadContrato?.Provincia?.Nombre ?? "-");
                        AddDataCell(table, "COD. POSTAL:", contrato.Ciudad.CodigoPostal);

                        // Fila 3
                        AddDataCell(table, "NRO. DE C.U.I.T.:", FormatearCuit(contrato.Cuit));
                        AddDataCell(table, "CODIGO CONTRATO:", contrato.Codigo.ToString("D4"));
                        AddDataCell(table, "PEDIDO NRO.:", pedido.Id.ToString("D6"));
                    });

                    col.Item().PaddingTop(8).PaddingBottom(4).Text(text =>
                    {
                        text.Span("Detalle de consorcios y CBU asociados al contrato ")
                            .FontSize(8);
                        text.Span(contrato.Codigo.ToString("D4")).Bold().FontSize(8);
                        text.Span(" para el pedido N° ").FontSize(8);
                        text.Span(pedido.Id.ToString("D6")).Bold().FontSize(8);
                        text.Span(":").FontSize(8);
                    });
                });

                // ================= CONTENT (TABLA + DECLARACIÓN) =================
                page.Content().Column(col =>
                {
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(38);   // Código
                            columns.ConstantColumn(72);   // CUIT
                            columns.RelativeColumn(1.5f); // Denominación
                            columns.RelativeColumn(1.4f); // Dirección
                            columns.ConstantColumn(48);   // CP
                            columns.RelativeColumn(1.5f); // Localidad y Provincia
                            columns.ConstantColumn(118);  // CBU
                            columns.ConstantColumn(72);   // CUIT-CBU
                            columns.ConstantColumn(48);   // Unidades
                        });

                        // Encabezado de tabla
                        table.Header(header =>
                        {
                            string[] headers =
                            {
                                "Cód.",
                                "CUIT",
                                "Denominación",
                                "Dirección",
                                "CP",
                                "Localidad y Provincia",
                                "CBU",
                                "CUIT de CBU",
                                "Unidades"
                            };

                            foreach (var h in headers)
                            {
                                header.Cell()
                                      .Background(Colors.Grey.Lighten3)
                                      .Border(0.5f)
                                      .BorderColor(Colors.Black)
                                      .Padding(3)
                                      .AlignCenter()
                                      .AlignMiddle()
                                      .Text(h)
                                      .Bold()
                                      .FontSize(7.5f);
                            }
                        });

                        // Filas de consorcios
                        foreach (var c in consorcios)
                        {
                            var locProv = c.Ciudad != null
                                ? $"{c.Ciudad.Nombre}{(c.Ciudad.Provincia != null ? " - " + c.Ciudad.Provincia.Nombre : "")}"
                                : "-";

                            AddBodyCell(table, c.Codigo.ToString("D4"), alignCenter: true);
                            AddBodyCell(table, FormatearCuit(c.Cuit), alignCenter: true);
                            AddBodyCell(table, c.Denominacion);
                            AddBodyCell(table, c.Domicilio);
                            AddBodyCell(table, c.Ciudad?.CodigoPostal ?? "-", alignCenter: true);
                            AddBodyCell(table, locProv);
                            AddBodyCell(table, c.Cbu ?? "-", alignCenter: true);
                            AddBodyCell(table, FormatearCuit(c.CbuCuit), alignCenter: true);
                            AddBodyCell(table, (c.UnidadesFuncionales ?? 0).ToString("D4"), alignCenter: true);
                        }
                    });

                    // Resumen de totales
                    col.Item()
                       .PaddingTop(6)
                       .PaddingBottom(10)
                       .Text($"--- {consorcios.Count:D4} Consorcios, {totalUnidades} unidades funcionales informados en este anexo ---")
                       .FontSize(7.5f)
                       .Bold()
                       .AlignCenter();

                    // Bloque de Declaración Jurada y Firma
                    col.Item()
                       .Border(0.5f)
                       .BorderColor(Colors.Grey.Darken1)
                       .Padding(8)
                       .Column(dj =>
                       {
                           dj.Item().Text(
                               "Cláusula de Veracidad y Conformidad: Quien suscribe, en representación de la administración detallada " +
                               "en el encabezado, declara bajo juramento que la totalidad de los datos identificatorios, fiscales, " +
                               "bancarios (CBU/CUIT) y operativos consignados en el presente anexo son exactos, completos y se encuentran " +
                               "vigentes. Asimismo, asume el compromiso de notificar de forma fehaciente a la plataforma cualquier " +
                               "modificación o actualización respecto de los consorcios declarados o sus cuentas asociadas. Los fondos " +
                               "gestionados a través del servicio corresponden exclusivamente a la liquidación y cobranza de expensas " +
                               "comunes, garantizando el cumplimiento de la normativa legal e impositiva aplicable en la materia."
                           ).FontSize(6.5f).LineHeight(1.25f);

                           dj.Item().PaddingTop(4)
                               .Text("Documento emitido en el marco del acuerdo de prestación de servicios. La firma del presente implica la aceptación de los términos detallados.")
                               .FontSize(6f).Italic();

                           dj.Item().PaddingTop(26).Row(row =>
                           {
                               row.RelativeItem().AlignCenter().Text("__________________________________\nFirma").FontSize(7.5f);
                               row.RelativeItem().AlignCenter().Text("__________________________________\nAclaración").FontSize(7.5f);
                               row.RelativeItem().AlignCenter().Text("____ / ____ / ________\nFecha (**)").FontSize(7.5f);
                           });
                       });
                });

                // ================= FOOTER =================
                page.Footer().AlignRight().Text(text =>
                {
                    text.DefaultTextStyle(x => x.FontSize(7));
                    text.Span("Página ");
                    text.CurrentPageNumber();
                    text.Span(" de ");
                    text.TotalPages();
                });
            });
        }).GeneratePdf();
    }

    private static void AddDataCell(TableDescriptor table, string label, string? value)
    {
        table.Cell()
             .Border(0.5f)
             .BorderColor(Colors.Grey.Lighten1)
             .PaddingVertical(3)
             .PaddingHorizontal(5)
             .Text(text =>
             {
                 text.Span(label + " ").Bold().FontSize(7.5f);
                 text.Span(string.IsNullOrWhiteSpace(value) ? "-" : value.ToUpper()).FontSize(7.5f);
             });
    }

    private static void AddBodyCell(TableDescriptor table, string? value, bool alignCenter = false)
    {
        var cell = table.Cell()
                        .Border(0.5f)
                        .BorderColor(Colors.Black)
                        .Padding(2.5f)
                        .AlignMiddle();

        if (alignCenter)
            cell = cell.AlignCenter();

        cell.Text(string.IsNullOrWhiteSpace(value) ? "-" : value).FontSize(7f);
    }

    private static string FormatearCuit(string? cuit)
    {
        if (string.IsNullOrWhiteSpace(cuit))
            return "-";

        var limpio = cuit.Replace("-", "").Trim();
        if (limpio.Length == 11)
            return $"{limpio.Substring(0, 2)}-{limpio.Substring(2, 8)}-{limpio.Substring(10, 1)}";

        return cuit;
    }
}