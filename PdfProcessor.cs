using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Document.Processor
{
    public class PdfProcessor : IExporter
    {
        public void Export(string filePath)
        {
            using var context = new AppDbContext();
            var products = context.Products
                .Include(p => p.Category)
                .ToList();

            var headers = new[] { "Id", "Name", "Price", "CategoryName", "Quantity" };

            QuestPDF.Settings.License = LicenseType.Community;
            QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Text("Product Report").Bold().FontSize(18);

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            foreach (var h in headers)
                                columns.RelativeColumn();
                        });

                        table.Header(header =>
                        {
                            foreach (var col in headers)
                                header.Cell()
                                    .Background(Colors.Grey.Lighten3)
                                    .Padding(4)
                                    .Text(col)
                                    .Bold();
                        });

                        foreach (var p in products)
                        {
                            var values = new[]
                            {
                                p.Id.ToString(),
                                p.Name,
                                p.Price.ToString(),
                                p.Category!.Name,
                                p.Quantity.ToString()
                            };
                            foreach (var val in values)
                                table.Cell().Padding(4).Text(val);
                        }
                    });
                });
            }).GeneratePdf(filePath);
        }
    }
}