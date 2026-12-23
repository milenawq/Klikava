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

        public async Task<List<ProductCardViewModel>> GetTopAsync(int count)
        {
            var products = await _productRepository.GetTopAsync(count);
            return products.Select(ToCard).ToList();
        }

        public async Task<ProductCardViewModel?> GetByIdAsync(int id)
        {
            var product = await _productRepository.GetPublishedByIdAsync(id);
            return product == null ? null : ToCard(product);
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
