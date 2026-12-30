namespace Klikava.ViewModels
{
    public class LanguageCurrencyViewModel
    {
        public string CurrentLanguage { get; set; } = "";
        public string CurrentCurrency { get; set; } = "";
        public string ReturnUrl { get; set; } = "/";

        public List<SettingOptionViewModel> Languages { get; set; } = new();
        public List<SettingOptionViewModel> Currencies { get; set; } = new();
    }
}
