using Klikava.ViewModels;

namespace Klikava.InterfacesServices
{
    public interface IProductService
    {
        Task<List<ProductCardViewModel>> GetAllAsync();

        Task<List<ProductCardViewModel>> GetTopAsync(int count, int? categoryId = null);

        Task<List<ProductCardViewModel>> GetDiscountedAsync(int count);

        // Каталог «Everything you need in one place!» с кнопкой «See more»
        Task<ProductPageViewModel> GetPageAsync(int page, int pageSize);

        // Один товар (null — нет такого или он не опубликован)
        Task<ProductCardViewModel?> GetByIdAsync(int id);

        // Несколько товаров по Id: корзина, избранное, история просмотров
        Task<List<ProductCardViewModel>> GetByIdsAsync(List<int> ids);

        // Сколько штук товара на складе
        Task<int> GetStockAsync(int productId);

        // Списание товара со склада при оформлении заказа
        Task<bool> DecreaseStockAsync(int productId, int quantity);
    }
}