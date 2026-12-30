using Klikava.Models;
using Microsoft.AspNetCore.Localization;
using System.Globalization;

namespace Klikava.Extensions
{
    // Класс для настройки языка, благодаря которому в Program.cs языки подключаются одной строкой.
    public static class LanguageExtensions
    {
        public static WebApplication UseLanguages(this WebApplication app)
        {
            var options = new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture(LanguageCodes.Default),

                SupportedCultures = new List<CultureInfo>
                {
                    new CultureInfo(LanguageCodes.Default)
                },

                SupportedUICultures = LanguageCodes.All
                    .Select(code => new CultureInfo(code))
                    .ToList(),

                RequestCultureProviders = new List<IRequestCultureProvider>
                {
                    new CookieRequestCultureProvider()
                }
            };

            app.UseRequestLocalization(options);
            return app;
        }
    }
}