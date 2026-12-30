using Klikava.Models.Entities;

namespace Klikava.InterfacesRepositories
{
    public interface ICategoryRepository : IRepository<Category>
    {
        // Главные категории вместе с подкатегориями — для меню
        Task<List<Category>> GetRootsWithChildrenAsync();

        // Есть ли товары в категории (нельзя удалить категорию с товарами — панель админа)
        Task<bool> HasProductsAsync(int categoryId);
    }
}
