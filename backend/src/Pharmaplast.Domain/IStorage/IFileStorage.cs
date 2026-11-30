namespace Pharmaplast.Domain.IStorage
{
    /// <summary>
    /// Where uploaded files live. Paths are relative ("2026/11/abc.png"). Today: a local folder (LocalFileStorage).
    /// Swap the implementation in InfrastructureDI to move to Azure Blob / S3 without touching services.
    /// </summary>
    public interface IFileStorage
    {
        /// <summary>Saves the stream under relativePath and returns that path.</summary>
        Task<string> SaveAsync(Stream content, string relativePath, CancellationToken ct = default);
        Task DeleteAsync(string relativePath, CancellationToken ct = default);
        Task<bool> ExistsAsync(string relativePath, CancellationToken ct = default);

        /// <summary>Public URL for a stored file, e.g. "/uploads/2026/11/abc.png".</summary>
        string GetPublicUrl(string relativePath);
    }
}
