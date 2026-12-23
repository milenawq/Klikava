using Klikava.InterfacesRepositories;
using Klikava.InterfacesServices;
using Klikava.Repositories;
using Klikava.Services;

namespace Klikava.Extensions
{
    // 2-й разработчик регистрирует здесь свои репозитории и сервисы
    public static class CatalogServiceExtensions
    {
        public static IServiceCollection AddCatalogServices(this IServiceCollection services)
        {
            // Репозитории
            services.AddScoped<IProductRepository, ProductRepository>();

            // Сервисы
            services.AddScoped<IProductService, ProductService>();

            return services;
        }
    }
}
