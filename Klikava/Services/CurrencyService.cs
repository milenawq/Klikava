using Klikava.InterfacesRepositories;
using Klikava.InterfacesServices;
using Klikava.Models;
using Klikava.Models.Entities;
using Microsoft.Extensions.Caching.Memory;
using System.Globalization;

namespace Klikava.Services
{
    public class CurrencyService : ICurrencyService
    {
        // Курс доллара к гривне на сегодняшний день
        private const string NbuUrl = "https://bank.gov.ua/NBUStatService/v1/statdirectory/exchange?valcode=USD&json";

        private readonly ICurrencyRepository _currencyRepository;
        private readonly IMemoryCache _cache;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<CurrencyService> _logger;

        public CurrencyService(ICurrencyRepository currencyRepository, IMemoryCache cache, IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor, ILogger<CurrencyService> logger)
        {
            _currencyRepository = currencyRepository;
            _cache = cache;
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public string GetCurrentCode()
        {
            var code = _httpContextAccessor.HttpContext?.Request.Cookies[CurrencyCodes.CookieName];

            if (code != null && CurrencyCodes.All.Contains(code))
                return code;

            return CurrencyCodes.Default;
        }

        public void SetCurrentCode(string code)
        {
            var response = _httpContextAccessor.HttpContext?.Response;

            if (response == null || !CurrencyCodes.All.Contains(code))
                return;

            response.Cookies.Append(CurrencyCodes.CookieName, code, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),  
                IsEssential = true,
                HttpOnly = true
            });
        }

        public async Task<string> FormatAsync(decimal priceUsd)
        {
            var code = GetCurrentCode();
            decimal rate = 1;

            if (code != CurrencyCodes.USD)
            {
                var foundRate = await GetRateAsync(code);

                if (foundRate == null)
                    code = CurrencyCodes.USD;
                else
                    rate = foundRate.Value;
            }

            var value = Math.Round(priceUsd * rate, 2);

            return value.ToString("0.##", CultureInfo.InvariantCulture) + " " + CurrencyCodes.GetSymbol(code);
        }

        private async Task<decimal?> GetRateAsync(string code)
        {
            var cacheKey = "currency_rate_" + code;

            if (_cache.TryGetValue(cacheKey, out decimal cachedRate))
                return cachedRate;

            var currency = await _currencyRepository.GetByCodeAsync(code);

            if (currency != null && currency.UpdatedAt > DateTime.UtcNow.AddDays(-1))
            {
                _cache.Set(cacheKey, currency.Rate, currency.UpdatedAt.AddDays(1) - DateTime.UtcNow);
                return currency.Rate;
            }

            decimal? nbuRate = null;
            if (code == CurrencyCodes.UAH)
                nbuRate = await LoadUsdToUahFromNbuAsync();

            if (nbuRate != null)
            {
                if (currency == null)
                {
                    currency = new Currency { Code = code, Rate = nbuRate.Value, UpdatedAt = DateTime.UtcNow };
                    await _currencyRepository.AddAsync(currency);
                }
                else
                {
                    currency.Rate = nbuRate.Value;
                    currency.UpdatedAt = DateTime.UtcNow;
                    await _currencyRepository.UpdateAsync(currency);
                }

                _cache.Set(cacheKey, nbuRate.Value, TimeSpan.FromDays(1));
                return nbuRate.Value;
            }

            if (currency != null)
            {
                _cache.Set(cacheKey, currency.Rate, TimeSpan.FromHours(1));
                return currency.Rate;
            }

            return null;
        }

        private async Task<decimal?> LoadUsdToUahFromNbuAsync()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(5);

                var rates = await client.GetFromJsonAsync<List<NbuRate>>(NbuUrl);
                var usd = rates?.FirstOrDefault(r => r.Cc == CurrencyCodes.USD);

                if (usd == null || usd.Rate <= 0)
                    return null;

                return usd.Rate;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to retrieve exchange rates from the NBU API");
                return null;
            }
        }
    }
}
