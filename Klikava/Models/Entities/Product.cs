namespace Klikava.Models.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Sku { get; set; }

        public decimal Price { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public string Tags { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
