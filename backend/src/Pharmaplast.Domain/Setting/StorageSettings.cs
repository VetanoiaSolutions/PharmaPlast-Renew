namespace Pharmaplast.Domain.Setting
{
    /// <summary>"Storage" section in appsettings.</summary>
    public class StorageSettings
    {
        /// <summary>Folder that holds uploaded files. Relative paths are resolved against the API's content root.</summary>
        public string RootPath { get; set; } = "uploads";

        /// <summary>URL prefix the API serves that folder under.</summary>
        public string PublicBaseUrl { get; set; } = "/uploads";

        public long MaxUploadBytes { get; set; } = 10 * 1024 * 1024;
    }
}
