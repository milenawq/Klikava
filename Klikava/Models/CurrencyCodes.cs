namespace Klikava.Models
{
    // Все валюты сайта в одном месте.
    public static class CurrencyCodes
    {
        public const string USD = "USD";
        public const string UAH = "UAH";

        // Валюта по умолчанию: все цены в БД хранятся в долларах
        public const string Default = USD;

        // Имя куки, в которой хранится выбранная валюта 
        public const string CookieName = "currency";

        public static readonly string[] All = { USD, UAH };

        // Значок валюты для вывода цены
        public static string GetSymbol(string code)
        {
            if (code == UAH)
                return "₴";

            return "$";
        }
    }
}
