namespace Klikava.InterfacesServices
{
    // Сервис валют: все цены в БД и все расчёты (сумма кошика, доставка, купоны) — в долларах.
    // В выбранную валюту цена переводится только при выводе на экран через FormatAsync.
    public interface ICurrencyService
    {
        // Выбранная валюта из куки
        string GetCurrentCode();

        // Сохранить выбор валюты в куки
        void SetCurrentCode(string code);

        // Форматирование цены в выбранной валюте 
        Task<string> FormatAsync(decimal priceUsd);
    }
}
