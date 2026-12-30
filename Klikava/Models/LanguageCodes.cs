namespace Klikava.Models
{
    // Все языки сайта
    public static class LanguageCodes
    {
        public const string English = "en";
        public const string Ukrainian = "uk";
        public const string Russian = "ru";

        public const string Default = English;
        public static readonly string[] All = { English, Russian, Ukrainian };
    }
}
