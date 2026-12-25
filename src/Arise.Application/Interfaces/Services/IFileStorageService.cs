namespace Arise.Application.Interfaces.Services
{
    public interface IFileStorageService
    {
        Task<string> UploadAsync(Stream fileContent, string fileName, string contentType, string folder, string? name, CancellationToken ct);
        Task DeleteAsync(string path, CancellationToken ct);
        string? GetUrl(string? path);
        Task<Stream?> DownloadASync(string path, CancellationToken ct);
    }
}
