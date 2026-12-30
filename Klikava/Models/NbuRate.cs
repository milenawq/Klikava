namespace Klikava.Models
{
    // Ответ API НБУ.
    // Пример ответа: [{"r030":840,"txt":"Долар США","rate":41.5,"cc":"USD","exchangedate":"28.12.2026"}]
    // Нужно только два поля, остальные игнорируются.
    public class NbuRate
    {
        public string Cc { get; set; } = "";   // код валюты: "USD"
        public decimal Rate { get; set; }      // сколько гривен стоит 1 единица валюты
    }
}