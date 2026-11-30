using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Pharmaplast.Application.Helpers
{
    public static partial class SlugHelper
    {
        /// <summary>"Incise &amp; Surgical Drapes®" -> "incise-surgical-drapes". Non-Latin text falls back to "item".</summary>
        public static string ToSlug(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "item";
            var decoded = System.Net.WebUtility.HtmlDecode(text).Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in decoded)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);

            var slug = NonSlugChars().Replace(sb.ToString().ToLowerInvariant(), "-").Trim('-');
            if (slug.Length > 180) slug = slug[..180].Trim('-');
            return slug.Length == 0 ? "item" : slug;
        }

        /// <summary>True for an already-clean slug: lower-case letters, digits and single dashes.</summary>
        public static bool IsValid(string slug) => ValidSlug().IsMatch(slug);

        [GeneratedRegex("[^a-z0-9]+")]
        private static partial Regex NonSlugChars();

        [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
        private static partial Regex ValidSlug();
    }
}
