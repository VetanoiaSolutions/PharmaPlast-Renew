namespace Pharmaplast.WpImporter
{
    public record ImportOptions(
        string WordPressConnection,
        string TargetConnection,
        string UploadsSource,
        string UploadsTarget,
        string? UploadsFallback,
        string Prefix,
        bool Reset)
    {
        public static ImportOptions? Parse(string[] args)
        {
            string? Get(string name)
            {
                var i = Array.IndexOf(args, name);
                return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
            }

            var wp = Get("--wp");
            var target = Get("--target");
            var source = Get("--uploads-source");
            var dest = Get("--uploads-target");
            if (wp == null || target == null || source == null || dest == null) return null;

            // Optional second folder, same layout as wp-content/uploads, checked when a file is missing from the source.
            var fallback = Get("--uploads-fallback");

            var prefix = Get("--prefix") ?? "wpqh_";
            if (!System.Text.RegularExpressions.Regex.IsMatch(prefix, "^[a-z0-9_]+$"))
                throw new ArgumentException("--prefix may only contain a-z, 0-9 and _");

            return new ImportOptions(wp, target, Path.GetFullPath(source), Path.GetFullPath(dest),
                fallback == null ? null : Path.GetFullPath(fallback), prefix, args.Contains("--reset"));
        }
    }
}
