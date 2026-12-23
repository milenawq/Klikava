using System.ComponentModel.DataAnnotations.Schema;

namespace Klikava.Models.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Sku { get; set; } = "";
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        [NotMapped] public bool InStock => Quantity > 0;
        public ProductStatus Status { get; set; } = ProductStatus.Draft;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public string? SellerId { get; set; }
        public ApplicationUser? Seller { get; set; }
        public string Tags { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string ImageUrl { get; set; } = "/img/no-photo.svg"; 
        public decimal? OldPrice { get; set; }                      
        public int SoldCount { get; set; }                          
        public double Rating { get; set; }                          
    }
    public enum ProductStatus { Draft = 0, Published = 1 }
}
