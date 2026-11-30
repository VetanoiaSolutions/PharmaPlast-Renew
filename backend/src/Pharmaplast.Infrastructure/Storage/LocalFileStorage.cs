using Microsoft.Extensions.Options;
using Pharmaplast.Domain.IStorage;
using Pharmaplast.Domain.Setting;

namespace Pharmaplast.Infrastructure.Storage
{
    /// <summary>Stores files in a folder on disk. The API serves that folder as static files (see Program.cs).</summary>
    public class LocalFileStorage(IOptions<StorageSettings> options) : IFileStorage
    {
        private readonly StorageSettings _settings = options.Value;

        public async Task<string> SaveAsync(Stream content, string relativePath, CancellationToken ct = default)
        {
            var fullPath = ToFullPath(relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            await using var file = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await content.CopyToAsync(file, ct);
            return Normalize(relativePath);
        }

        public Task DeleteAsync(string relativePath, CancellationToken ct = default)
        {
            var fullPath = ToFullPath(relativePath);
            if (File.Exists(fullPath)) File.Delete(fullPath);
            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(string relativePath, CancellationToken ct = default)
            => Task.FromResult(File.Exists(ToFullPath(relativePath)));

        public string GetPublicUrl(string relativePath)
        {
            var segments = Normalize(relativePath).Split('/').Select(Uri.EscapeDataString);
            return $"{_settings.PublicBaseUrl.TrimEnd('/')}/{string.Join('/', segments)}";
        }

        private static string Normalize(string relativePath) => relativePath.Replace('\\', '/').TrimStart('/');

        /// <summary>Resolves a relative path and refuses anything that escapes the storage root ("../").</summary>
        private string ToFullPath(string relativePath)
        {
            var root = Path.GetFullPath(_settings.RootPath);
            var full = Path.GetFullPath(Path.Combine(root, Normalize(relativePath)));
            if (!full.StartsWith(root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Invalid storage path.");
            return full;
        }
    }
}
