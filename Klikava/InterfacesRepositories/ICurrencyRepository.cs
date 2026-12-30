using Klikava.Models.Entities;

namespace Klikava.InterfacesRepositories
{
    public interface ICurrencyRepository : IRepository<Currency>
    {
        Task<Currency?> GetByCodeAsync(string code);
    }
}
