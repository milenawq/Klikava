namespace Klikava.Models.Entities
{
    // Таблица Currencies: последний полученный курс валюты
    public class Currency
    {
        public int Id { get; set; }
        public string Code { get; set; } = "";
        public decimal Rate { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
