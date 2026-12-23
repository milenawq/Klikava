using Klikava.ViewModels;

namespace Klikava.InterfacesServices
{
    public interface IProductService
    {
        Task<List<ProductCardViewModel>> GetAllAsync();          
        Task<List<ProductCardViewModel>> GetTopAsync(int count);   
        Task<ProductCardViewModel?> GetByIdAsync(int id);          
    }
}