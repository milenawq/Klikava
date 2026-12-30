using Klikava.InterfacesRepositories;
using Klikava.InterfacesServices;
using Klikava.Models.Entities;
using Klikava.ViewModels;
using Microsoft.Extensions.Caching.Memory;

namespace Klikava.Services
{
    public class CategoryService : ICategoryService
    {
        // Ключ, под которым меню лежит в кеше
        private const string MenuCacheKey = "categories_menu";

        private readonly ICategoryRepository _categoryRepository;
        private readonly IMemoryCache _cache;

        public CategoryService(ICategoryRepository categoryRepository, IMemoryCache cache)
        {
            _categoryRepository = categoryRepository;
            _cache = cache;
        }

        public async Task<List<CategoryViewModel>> GetMenuAsync()
        {
            if (_cache.TryGetValue(MenuCacheKey, out List<CategoryViewModel>? cachedMenu) && cachedMenu != null)
                return cachedMenu;

            var categories = await _categoryRepository.GetRootsWithChildrenAsync();
            var menu = categories.Select(ToViewModel).ToList();

            _cache.Set(MenuCacheKey, menu, TimeSpan.FromHours(1));
            return menu;
        }

        public async Task<CategoryViewModel?> GetByIdAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            return category == null ? null : ToViewModel(category);
        }

        public void ClearCache()
        {
            _cache.Remove(MenuCacheKey);
        }

        private static CategoryViewModel ToViewModel(Category c)
        {
            return new CategoryViewModel
            {
                Id = c.Id,
                Name = c.Name,
                ParentCategoryId = c.ParentCategoryId,
                Children = c.Children.Select(ToViewModel).ToList()
            };
        }
    }
}
