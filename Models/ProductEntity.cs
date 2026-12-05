using CsvHelper;

namespace Document.Processor.Models
{
    public class ProductEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }

        [CsvIgnore]
        public CategoryEntity Category { get; set; }

        private int _quantity;
        public int Quantity
        {
            get
            {
                return _quantity;
            }
            set
            {
                if (_quantity < 0)
                    throw new ArgumentException("Quantity can not be less then 0");
                _quantity = value;
            }
        }
        public bool IsDeleted { get; set; }
    }
}


