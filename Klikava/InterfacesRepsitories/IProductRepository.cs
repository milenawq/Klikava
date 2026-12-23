using Klikava.Models.Entities;

namespace Klikava.Repositories.Catalog
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<List<Product>> GetPublishedAsync();          
        Task<List<Product>> GetTopAsync(int count);       
        Task<Product?> GetPublishedByIdAsync(int id);     
        Task<bool> SkuExistsAsync(string sku);            
    }
}
