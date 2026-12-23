using Klikava.Data;
using Klikava.InterfacesRepositories;
using Klikava.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Klikava.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _db;

        public ProductRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _db.Products
                .Include(p => p.Category)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _db.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddAsync(Product product)
        {
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            _db.Products.Update(product);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product != null)
            {
                _db.Products.Remove(product);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<List<Product>> GetPublishedAsync()
        {
            return await _db.Products
                .Where(p => p.Status == ProductStatus.Published)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Product>> GetTopAsync(int count)
        {
            return await _db.Products
                .Where(p => p.Status == ProductStatus.Published)
                .OrderByDescending(p => p.SoldCount)
                .Take(count)
                .ToListAsync();
        }

        public async Task<Product?> GetPublishedByIdAsync(int id)
        {
            return await _db.Products
                .Where(p => p.Status == ProductStatus.Published)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> SkuExistsAsync(string sku)
        {
            return await _db.Products.AnyAsync(p => p.Sku == sku);
        }
    }
}
