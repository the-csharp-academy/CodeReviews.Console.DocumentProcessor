using Document.Processor.Models;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;

namespace Document.Processor
{
    public class DocxProcessor : IImporter, IExporter
    {
        public void Export(string filePath)
        {
            using var context = new AppDbContext();
            var products = context.Products
                .Include(p => p.Category)
                .ToList();

            var headers = new[] { "Id", "Name", "Price", "CategoryName", "Quantity" };

            using var doc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
            var mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document(new Body());

            var body = mainPart.Document.Body;
            var table = new Table();

            var borders = new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 4 },
                new BottomBorder { Val = BorderValues.Single, Size = 4 },
                new LeftBorder { Val = BorderValues.Single, Size = 4 },
                new RightBorder { Val = BorderValues.Single, Size = 4 },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 });

            table.AppendChild(new TableProperties(borders));

            var headerRow = new TableRow();
            foreach (var h in headers)
                headerRow.Append(new TableCell(new Paragraph(new Run(new Text(h)))));
            table.Append(headerRow);

            foreach (var p in products)
            {
                var row = new TableRow();
                foreach (var val in new[] { p.Id.ToString(), p.Name, p.Price.ToString(), p.Category!.Name, p.Quantity.ToString() })
                    row.Append(new TableCell(new Paragraph(new Run(new Text(val)))));
                table.Append(row);
            }

            body.Append(table);
            mainPart.Document.Save();
        }

        public void Import(string filePath)
        {
            using var doc = WordprocessingDocument.Open(filePath, false);
            var table = doc.MainDocumentPart?.Document.Body?.Elements<Table>().FirstOrDefault();
            if (table == null) return;

            using var context = new AppDbContext();

            foreach (var row in table.Elements<TableRow>().Skip(1)) 
            {
                var cells = row.Elements<TableCell>()
                    .Select(c => string.Concat(c.Descendants<Text>().Select(t => t.Text)).Trim())
                    .ToList();

                if (cells.Count < 5) continue;

                var dto = new GetProductDTO
                {
                    Id = int.Parse(cells[0]),
                    Name = cells[1],
                    Price = decimal.Parse(cells[2]),
                    CategoryName = cells[3],
                    Quantity = int.Parse(cells[4])
                };

                var category = context.Categories.FirstOrDefault(c => c.Name == dto.CategoryName);
                if (category == null)
                {
                    category = new CategoryEntity { Name = dto.CategoryName };
                    context.Categories.Add(category);
                    context.SaveChanges();
                }

                context.Products.Add(new ProductEntity
                {
                    Id = dto.Id,
                    Name = dto.Name,
                    Price = dto.Price,
                    Quantity = dto.Quantity,
                    CategoryId = category.Id
                });
            }

            context.SaveChanges();
        }
    }
}