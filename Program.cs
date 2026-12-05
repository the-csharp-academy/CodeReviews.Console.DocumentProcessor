using Document.Processor.Models;
using Microsoft.EntityFrameworkCore;

namespace Document.Processor
{
    public partial class Program
    {
        [STAThread]
        static void Main()
        {
            Console.WriteLine("Choose option");
            Console.WriteLine("0 - import\n1 - export\n2 - exit");

            while (true)
            {
                var choice = Console.ReadLine();
                try
                {
                    if (choice == "0")
                    {
                        using var dialog = new OpenFileDialog
                        {
                            Filter = "(*.csv)|*.csv|(*.docx)|*.docx"
                        };

                        if (dialog.ShowDialog() == DialogResult.OK)
                        {
                            var filePath = dialog.FileName;
                            var exporter = GetImporter(Path.GetExtension(filePath));
                            using var context = new AppDbContext();
                            exporter.Import(filePath);
                            Console.WriteLine("Import completed");
                        }
                    }

                    else if (choice == "1")
                    {
                        using var dialog = new SaveFileDialog
                        {
                            Filter = "(*.pdf)|*.pdf|(*.csv)|*.csv|(*.docx)|*.docx",
                            DefaultExt = "csv",
                            FileName = "export"
                        };

                        if (dialog.ShowDialog() == DialogResult.OK)
                        {
                            var filePath = dialog.FileName;
                            using var context = new AppDbContext();
                            var exporter = GetExporter(Path.GetExtension(filePath));
                            exporter.Export(filePath);
                            Console.WriteLine("Export completed");
                        }
                    }

                    else if (choice == "2")
                        break;

                    else
                        Console.WriteLine("Invalid operation");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }         
            }   
        }

        private static List<GetProductDTO> GetProducts(List<ProductEntity> products)
        {
            return products.Select(p => new GetProductDTO
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryName = p.Category.Name,
                Quantity = p.Quantity,
            }).ToList();
        }

        private static IExporter GetExporter(string extension)
        {
            switch (extension)
            {
                case ".csv": return new CsvProcessor();
                case ".pdf": return new PdfProcessor();
                case ".docx": return new DocxProcessor();
                default: break;
            }
            throw new NotImplementedException();
        }

        private static IImporter GetImporter(string extension) 
        {
            switch (extension)
            {
                case ".csv": return new CsvProcessor();
                case ".docx": return new DocxProcessor();
                default: break;
            }
            throw new NotImplementedException();
        }
    }

}
