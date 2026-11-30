using System.Text.RegularExpressions;

namespace Pharmaplast.Application.Helpers
{
    /// <summary>What links and videos stored by editors may point to (keeps "javascript:" and similar out of the page).</summary>
    public static partial class UrlRules
    {
        /// <summary>https/http URL, mailto:/tel:, or a site path such as "/product/x" (not "//host").</summary>
        public static bool IsSafeLink(string? url)
            => string.IsNullOrWhiteSpace(url) || SitePath().IsMatch(url.Trim()) || Absolute().IsMatch(url.Trim()) || Contact().IsMatch(url.Trim());

        /// <summary>YouTube or Vimeo page/embed URL, or a video uploaded to /uploads/.</summary>
        public static bool IsSafeVideo(string? url)
            => string.IsNullOrWhiteSpace(url) || Video().IsMatch(url.Trim()) || UploadedVideo().IsMatch(url.Trim());

        [GeneratedRegex(@"^/(?!/)[^\s]*$")] private static partial Regex SitePath();
        [GeneratedRegex(@"^https?://[^\s/$.?#][^\s]*$", RegexOptions.IgnoreCase)] private static partial Regex Absolute();
        [GeneratedRegex(@"^(mailto|tel):[^\s]+$", RegexOptions.IgnoreCase)] private static partial Regex Contact();
        [GeneratedRegex(@"^https://(www\.|m\.)?(youtube\.com|youtu\.be|youtube-nocookie\.com|vimeo\.com|player\.vimeo\.com)/[^\s]+$", RegexOptions.IgnoreCase)] private static partial Regex Video();
        [GeneratedRegex(@"^/uploads/[^\s]+\.(mp4|webm)$", RegexOptions.IgnoreCase)] private static partial Regex UploadedVideo();
    }
}
