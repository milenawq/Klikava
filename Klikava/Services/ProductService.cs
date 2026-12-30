using Klikava.InterfacesRepositories;
using Klikava.InterfacesServices;
using Klikava.Models.Entities;
using Klikava.ViewModels;

namespace Klikava.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<List<ProductCardViewModel>> GetAllAsync()
        {
            var products = await _productRepository.GetPublishedAsync();
            return products.Select(ToCard).ToList();
        }

        public async Task<List<ProductCardViewModel>> GetTopAsync(int count, int? categoryId = null)
        {
            var products = await _productRepository.GetTopAsync(count, categoryId);
            return products.Select(ToCard).ToList();
        }

        public async Task<List<ProductCardViewModel>> GetDiscountedAsync(int count)
        {
            var products = await _productRepository.GetDiscountedAsync(count);
            return products.Select(ToCard).ToList();
        }

        public async Task<ProductPageViewModel> GetPageAsync(int page, int pageSize)
        {
            if (page < 1)
                page = 1;

            var skip = (page - 1) * pageSize;
            var products = await _productRepository.GetPublishedPageAsync(skip, pageSize + 1);

            return new ProductPageViewModel
            {
                Items = products.Take(pageSize).Select(ToCard).ToList(),
                Page = page,
                HasMore = products.Count > pageSize
            };
        }

        public async Task<ProductCardViewModel?> GetByIdAsync(int id)
        {
            var product = await _productRepository.GetPublishedByIdAsync(id);
            return product == null ? null : ToCard(product);
        }

        public async Task<List<ProductCardViewModel>> GetByIdsAsync(List<int> ids)
        {
            if (ids.Count == 0)
                return new List<ProductCardViewModel>();

            var products = await _productRepository.GetPublishedByIdsAsync(ids);
            return products.Select(ToCard).ToList();
        }

        public async Task<int> GetStockAsync(int productId)
        {
            var product = await _productRepository.GetPublishedByIdAsync(productId);
            return product == null ? 0 : product.Quantity;
        }

        public async Task<bool> DecreaseStockAsync(int productId, int quantity)
        {
            var product = await _productRepository.GetByIdAsync(productId);

            if (product == null || quantity <= 0 || product.Quantity < quantity)
                return false;

            product.Quantity -= quantity;
            product.SoldCount += quantity;

            await _productRepository.UpdateAsync(product);
            return true;
        }

        private static ProductCardViewModel ToCard(Product p)
        {
            return new ProductCardViewModel
            {
                Id = p.Id,
                Name = p.Name,
                ImageUrl = p.ImageUrl,
                Price = p.Price,
                OldPrice = p.OldPrice,
                SoldCount = p.SoldCount,
                Rating = p.Rating
            };
        }
    }
}
