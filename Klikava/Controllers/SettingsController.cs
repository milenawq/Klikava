using Klikava.InterfacesServices;
using Klikava.Models;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace Klikava.Controllers
{
    public class SettingsController : Controller
    {
        private readonly ICurrencyService _currencyService;

        public SettingsController(ICurrencyService currencyService)
        {
            _currencyService = currencyService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetLanguage(string code, string? returnUrl)
        {
            if (LanguageCodes.All.Contains(code))
            {
                var cookieValue = CookieRequestCultureProvider.MakeCookieValue(
                    new RequestCulture(LanguageCodes.Default, code));

                Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName, cookieValue,
                    new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddYears(1),
                        IsEssential = true
                    });
            }

            return BackTo(returnUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetCurrency(string code, string? returnUrl)
        {
            _currencyService.SetCurrentCode(code); 
            return BackTo(returnUrl);
        }

        private IActionResult BackTo(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }
    }
}
