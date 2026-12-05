using CsvHelper;
using Document.Processor.Models;
using Microsoft.EntityFrameworkCore;

namespace Document.Processor
{
    public class CsvProcessor : IImporter, IExporter
    {
        public void Import(string filePath)
        {
            using var csv = CsvReader.FromFile(filePath);
            var result = csv.GetRecords<GetProductDTO>().ToList();
            using var context = new AppDbContext();
            var categoryNames = result.Select(d => d.CategoryName).Distinct().ToHashSet();
            var existing = context.Categories.ToDictionary(c => c.Name);
            foreach (var name in categoryNames)
            {
                if (!existing.ContainsKey(name))
                {
                    var newCat = new CategoryEntity { Name = name };
                    context.Categories.Add(newCat);
                    existing[name] = newCat;
                }
            }
            context.SaveChanges();
            var products = result.Select(dto => new ProductEntity
            {
                Id = dto.Id,
                Name = dto.Name,
                Price = dto.Price,
                Quantity = dto.Quantity,
                CategoryId = existing[dto.CategoryName].Id
            });

            context.Products.AddRange(products);
            context.SaveChanges();
        }

        public void Export(string filePath)
        {
            using var context = new AppDbContext();
            var products = context.Products
                .Include(p => p.Category)
                .ToList();

            var dtos = products.Select(p => new GetProductDTO
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryName = p.Category!.Name,
                Quantity = p.Quantity
            }).ToList();

            var options = new CsvWriterOptions
            {
                Separator = ';'
            };
            using var writer = CsvWriter.ToFile(filePath, options);
            writer.WriteRecords(dtos);
        }
    }
}
