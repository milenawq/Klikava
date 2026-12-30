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
            services.AddMemoryCache();         
            services.AddHttpClient();          
            services.AddHttpContextAccessor();
            services.AddLocalization(options => options.ResourcesPath = "Resources"); // папка для .resx

            // Репозитории
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ICurrencyRepository, CurrencyRepository>();

            // Сервисы
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ICurrencyService, CurrencyService>();

            return services;
        }
    }
}
