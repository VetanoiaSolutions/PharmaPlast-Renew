namespace Pharmaplast.Domain.Constants
{
    /// <summary>
    /// Site languages. English is the source text; Arabic has its own columns (ArName, ArTitle...);
    /// the other languages are stored in the Translations table and laid over the English text when requested.
    /// </summary>
    public static class Languages
    {
        public const string English = "en";
        public const string Arabic = "ar";

        public static readonly string[] Overlay = { "fr", "pl", "it", "de", "pt", "ru", "cs", "es" };
        public static readonly string[] All = new[] { English, Arabic }.Concat(Overlay).ToArray();

        /// <summary>True when the language's text comes from the Translations table.</summary>
        public static bool UsesOverlay(string? lang) => lang != null && Overlay.Contains(lang);
    }

    public static class TranslatableTypes
    {
        public const string Category = "Category";
        public const string Product = "Product";
        public const string ContentItem = "ContentItem";
    }

    public static class TranslatableFields
    {
        public const string Name = "name";
        public const string Description = "description";
        public const string ShortDescription = "shortDescription";
        public const string Title = "title";
        public const string Subtitle = "subtitle";
        public const string Body = "body";
        public const string LinkText = "linkText";
    }
}
