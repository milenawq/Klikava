using Klikava.Data;
using Klikava.InterfacesRepositories;
using Klikava.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Klikava.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _db;

        public CategoryRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _db.Categories
                .OrderBy(c => c.Id)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _db.Categories
                .Include(c => c.Children)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AddAsync(Category category)
        {
            _db.Categories.Add(category);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            _db.Categories.Update(category);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _db.Categories.FindAsync(id);
            if (category != null)
            {
                _db.Categories.Remove(category);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<List<Category>> GetRootsWithChildrenAsync()
        {
            return await _db.Categories
                .Where(c => c.ParentCategoryId == null)
                .Include(c => c.Children.OrderBy(child => child.Id))
                .OrderBy(c => c.Id)
                .ToListAsync();
        }

        public async Task<bool> HasProductsAsync(int categoryId)
        {
            return await _db.Products.AnyAsync(p => p.CategoryId == categoryId);
        }
    }
}
