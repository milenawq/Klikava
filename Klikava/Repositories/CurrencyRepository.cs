using Klikava.Data;
using Klikava.InterfacesRepositories;
using Klikava.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Klikava.Repositories
{
    public class CurrencyRepository : ICurrencyRepository
    {
        private readonly ApplicationDbContext _db;

        public CurrencyRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<Currency>> GetAllAsync()
        {
            return await _db.Currencies.OrderBy(c => c.Code).ToListAsync();
        }

        public async Task<Currency?> GetByIdAsync(int id)
        {
            return await _db.Currencies.FindAsync(id);
        }

        public async Task AddAsync(Currency currency)
        {
            _db.Currencies.Add(currency);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Currency currency)
        {
            _db.Currencies.Update(currency);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var currency = await _db.Currencies.FindAsync(id);
            if (currency != null)
            {
                _db.Currencies.Remove(currency);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<Currency?> GetByCodeAsync(string code)
        {
            return await _db.Currencies.FirstOrDefaultAsync(c => c.Code == code);
        }
    }
}
