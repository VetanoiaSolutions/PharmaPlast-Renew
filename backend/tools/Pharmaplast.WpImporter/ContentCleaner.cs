using System.Net;
using System.Text.RegularExpressions;

namespace Pharmaplast.WpImporter
{
    /// <summary>Turns WordPress/ACF HTML into clean HTML for the new site.</summary>
    public static partial class ContentCleaner
    {
        /// <summary>Files referenced from content that may be copied (no scripts, no SVG).</summary>
        public static readonly HashSet<string> CopyableExtensions = new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".pdf" };

        /// <summary>
        /// - drops test placeholders and accordion-title leftovers;
        /// - strips style/class/id/data-* attributes and empty spans;
        /// - points wp-content/uploads links at /uploads/ and collects those paths in <paramref name="referencedFiles"/>;
        /// - adds paragraphs to plain text (WordPress adds them only when rendering).
        /// Returns "" when nothing meaningful is left.
        /// </summary>
        public static string Clean(string? html, ISet<string> referencedFiles)
        {
            if (string.IsNullOrWhiteSpace(html)) return "";
            if (TestPlaceholder().IsMatch(html)) return "";

            var s = html.Replace("\r\n", "\n");
            s = SpoilerTitle().Replace(s, "");
            s = Shortcode().Replace(s, "");
            s = Comments().Replace(s, "");
            s = Attributes().Replace(s, "");
            s = EmptySpan().Replace(s, "$1");

            s = UploadsUrl().Replace(s, m =>
            {
                var path = WebUtility.HtmlDecode(m.Groups["path"].Value);
                if (CopyableExtensions.Contains(Path.GetExtension(path))) referencedFiles.Add(path);
                return "/uploads/" + m.Groups["path"].Value;
            });
            // Remaining links to the old site become relative (they are re-routed by the frontend or simply 404).
            s = OldSite().Replace(s, "/");

            if (!BlockTag().IsMatch(s)) s = AutoParagraph(s);
            s = MultiBlank().Replace(s, "\n").Trim();

            return PlainText(s).Length == 0 && !s.Contains("<img", StringComparison.OrdinalIgnoreCase) ? "" : s;
        }

        /// <summary>HTML -> single-line plain text (for short descriptions and emptiness checks).</summary>
        public static string PlainText(string? html)
        {
            if (string.IsNullOrWhiteSpace(html)) return "";
            var text = WebUtility.HtmlDecode(Tags().Replace(Shortcode().Replace(html, " "), " "));
            return Whitespace().Replace(text, " ").Trim();
        }

        private static string AutoParagraph(string text)
            => string.Join("\n", Regex.Split(text.Trim(), @"\n\s*\n")
                .Where(p => p.Trim().Length > 0)
                .Select(p => "<p>" + p.Trim().Replace("\n", "<br>") + "</p>"));

        [GeneratedRegex(@"^\s*test\s+Product\s+Info", RegexOptions.IgnoreCase)] private static partial Regex TestPlaceholder();
        [GeneratedRegex(@"<div[^>]*class=""[^""]*su-spoiler-title[^""]*""[^>]*>.*?</div>", RegexOptions.IgnoreCase | RegexOptions.Singleline)] private static partial Regex SpoilerTitle();
        [GeneratedRegex(@"\[/?[a-z_]+(?:\s[^\]]*)?\]", RegexOptions.IgnoreCase)] private static partial Regex Shortcode();
        [GeneratedRegex(@"<!--.*?-->", RegexOptions.Singleline)] private static partial Regex Comments();
        [GeneratedRegex(@"\s(?:style|class|id|data-[\w-]+|tabindex|role|aria-[\w-]+)\s*=\s*(""[^""]*""|'[^']*')", RegexOptions.IgnoreCase)] private static partial Regex Attributes();
        [GeneratedRegex(@"<span>(.*?)</span>", RegexOptions.IgnoreCase | RegexOptions.Singleline)] private static partial Regex EmptySpan();
        [GeneratedRegex(@"https?://(?:www\.)?(?:pharmaplast-online\.net|pharma\.local)/wp-content/uploads/(?<path>[^""'\s)<>?#]+)", RegexOptions.IgnoreCase)] private static partial Regex UploadsUrl();
        [GeneratedRegex(@"https?://(?:www\.)?(?:pharmaplast-online\.net|pharma\.local)/", RegexOptions.IgnoreCase)] private static partial Regex OldSite();
        [GeneratedRegex(@"<(p|div|ul|ol|table|h[1-6]|br|li)\b", RegexOptions.IgnoreCase)] private static partial Regex BlockTag();
        [GeneratedRegex(@"\n{2,}")] private static partial Regex MultiBlank();
        [GeneratedRegex(@"<[^>]+>")] private static partial Regex Tags();
        [GeneratedRegex(@"\s+")] private static partial Regex Whitespace();
    }
}
