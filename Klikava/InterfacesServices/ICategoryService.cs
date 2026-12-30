using Klikava.ViewModels;

namespace Klikava.InterfacesServices
{
    public interface ICategoryService
    {
        Task<List<CategoryViewModel>> GetMenuAsync();

        Task<CategoryViewModel?> GetByIdAsync(int id);

        void ClearCache();
    }
}
