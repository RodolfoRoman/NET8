using BitSuite.Mvc.DTO;
using QuestPDF.Infrastructure;
using System.Globalization;
using System.Reflection.Metadata;
using QuestPDF.Fluent;
using Document = QuestPDF.Fluent.Document;
using QuestPDF.Helpers;

namespace BitSuite.Mvc.Services
{
    public interface IPdfService
    {
        byte[] BuildProductosPdf(IEnumerable<ProductoDto> productos);
    }

    public class PdfService : IPdfService
    {
        public byte[] BuildProductosPdf(IEnumerable<ProductoDto> productos)
        {
            // Opcional: formato moneda
            var culture = new CultureInfo("es-GT");

            // Requerido por QuestPDF (modo de licencia)
            QuestPDF.Settings.License = LicenseType.Community;

            var bytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));
                    page.Header()
                        .Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text("Listado de Productos").SemiBold().FontSize(16);
                                col.Item().Text($"Generado: {DateTime.Now:yyyy-MM-dd HH:mm}");
                            });
                        });

                    page.Content()
                        .Table(table =>
                        {
                            // Definir columnas
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(40);   // Id
                                columns.RelativeColumn(1);    // Código
                                columns.RelativeColumn(2);    // Nombre
                                columns.RelativeColumn(1);    // Precio
                            });

                            // Encabezados
                            table.Header(header =>
                            {
                                header.Cell().Element(CellHeader).Text("Id");
                                header.Cell().Element(CellHeader).Text("Código");
                                header.Cell().Element(CellHeader).Text("Nombre");
                                header.Cell().Element(CellHeader).AlignRight().Text("Precio");
                            });

                            foreach (var p in productos)
                            {
                                table.Cell().Element(CellBody).Text(p.Id.ToString());
                                table.Cell().Element(CellBody).Text(p.Codigo);
                                table.Cell().Element(CellBody).Text(p.Nombre);
                                table.Cell().Element(CellBody).AlignRight()
                                    .Text(p.PrecioBase.ToString("N2", culture));
                            }

                            static IContainer CellHeader(IContainer c) =>
                                c.PaddingVertical(5).Background(Colors.Grey.Lighten2).PaddingHorizontal(5);

                            static IContainer CellBody(IContainer c) =>
                                c.BorderBottom(1).BorderColor(Colors.Grey.Lighten3).PaddingVertical(4).PaddingHorizontal(5);
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(txt =>
                        {
                            txt.Span("Página ");
                            txt.CurrentPageNumber();
                            txt.Span(" de ");
                            txt.TotalPages();
                        });
                });
            }).GeneratePdf();

            return bytes;
        }
    }
}
