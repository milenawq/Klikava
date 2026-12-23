namespace Klikava.Extensions
{
    // 1-й разработчик регистрирует здесь свои репозитории и сервисы
    public static class ShopServiceExtensions
    {
        public static IServiceCollection AddShopServices(this IServiceCollection services)
        {
            // Репозитории
            // services.AddScoped<ICartRepository, CartRepository>();
            // services.AddScoped<IOrderRepository, OrderRepository>();

            // Сервисы
            // services.AddScoped<ICartService, CartService>();
            // services.AddScoped<IOrderService, OrderService>();

            return services;
        }
    }
}
