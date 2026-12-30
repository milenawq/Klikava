using Klikava.Models.Entities;

namespace Klikava.InterfacesRepositories
{
    public interface IProductRepository : IRepository<Product>
    {
        // Все опубликованные товары
        Task<List<Product>> GetPublishedAsync();

        // Самые продаваемые. categoryId = null — все категории (вкладка All),
        // иначе — товары категории и её подкатегорий (вкладки Home and comfort, Kitchen...)
        Task<List<Product>> GetTopAsync(int count, int? categoryId = null);

        // Товары со скидкой (есть старая цена) — блок Hot discounts
        Task<List<Product>> GetDiscountedAsync(int count);

        // Порция опубликованных товаров: пропустить skip штук, взять take штук
        Task<List<Product>> GetPublishedPageAsync(int skip, int take);

        // Опубликованные товары по списку Id (корзина, избранное, история просмотров)
        Task<List<Product>> GetPublishedByIdsAsync(List<int> ids);

        // Один опубликованный товар
        Task<Product?> GetPublishedByIdAsync(int id);

        // Есть ли уже товар с таким артикулом (для формы Add products)
        Task<bool> SkuExistsAsync(string sku);
    }
}