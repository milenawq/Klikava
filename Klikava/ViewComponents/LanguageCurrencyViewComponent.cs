using Klikava.InterfacesServices;
using Klikava.Models;
using Klikava.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Klikava.ViewComponents
{
    public class LanguageCurrencyViewComponent : ViewComponent
    {
        private readonly ICurrencyService _currencyService;

        public LanguageCurrencyViewComponent(ICurrencyService currencyService)
        {
            _currencyService = currencyService;
        }

        public IViewComponentResult Invoke()
        {
            var model = new LanguageCurrencyViewModel
            {
                CurrentLanguage = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName,
                CurrentCurrency = _currencyService.GetCurrentCode(),
               
                ReturnUrl = HttpContext.Request.Path + HttpContext.Request.QueryString,

                Languages = new List<SettingOptionViewModel>
                {
                    new SettingOptionViewModel { Code = LanguageCodes.English,   Name = "English",   FlagUrl = "/img/flags/us.svg" },
                    new SettingOptionViewModel { Code = LanguageCodes.Russian,   Name = "Russian",   FlagUrl = "/img/flags/ru.svg" },
                    new SettingOptionViewModel { Code = LanguageCodes.Ukrainian, Name = "Ukrainian", FlagUrl = "/img/flags/ua.svg" }
                },

                Currencies = new List<SettingOptionViewModel>
                {
                    new SettingOptionViewModel { Code = CurrencyCodes.USD, Name = "USD", FlagUrl = "/img/flags/us.svg" },
                    new SettingOptionViewModel { Code = CurrencyCodes.UAH, Name = "UAH", FlagUrl = "/img/flags/ua.svg" }
                }
            };

            return View(model);
        }
    }
}
