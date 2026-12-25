using Arise.Application.Interfaces.Services;
using Azure;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;

namespace Arise.Infrastructure.Storage
{
    public class AzureBlobStorageService : IFileStorageService
    {
        private static readonly TimeSpan SasWindow = TimeSpan.FromHours(1);

        private readonly BlobContainerProvider _containerProvider;

        public AzureBlobStorageService(BlobContainerProvider containerProvider)
        {
            _containerProvider = containerProvider;
        }

        public async Task<string> UploadAsync(Stream fileContent, string fileName, string contentType, string folder, string? name, CancellationToken ct)
        {
            var container = await _containerProvider.GetContainerAsync(ct);

            var blobPath = BuildBlobPath(fileName, folder, name);
            var blobClient = container.GetBlobClient(blobPath);

            if (fileContent.CanSeek)
                fileContent.Position = 0;

            await blobClient.UploadAsync(
                fileContent,
                new BlobHttpHeaders { ContentType = contentType },
                cancellationToken: ct);

            return blobPath;
        }

        public async Task DeleteAsync(string path, CancellationToken ct)
        {
            var container = await _containerProvider.GetContainerAsync(ct);

            await container.GetBlobClient(path).DeleteIfExistsAsync(cancellationToken: ct);
        }

        public string? GetUrl(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return null;

            if (Uri.TryCreate(path, UriKind.Absolute, out var absolute)
                && (absolute.Scheme == Uri.UriSchemeHttps || absolute.Scheme == Uri.UriSchemeHttp))
                return path;

            var blobClient = _containerProvider.Container.GetBlobClient(path);

            if (!blobClient.CanGenerateSasUri)
                throw new InvalidOperationException(
                    "No se puede generar la URL SAS: la cadena de conexión de BlobStorage debe incluir AccountKey.");

            var now = DateTimeOffset.UtcNow;
            var windowStart = new DateTimeOffset(now.Year, now.Month, now.Day, now.Hour, 0, 0, TimeSpan.Zero);
            var expiresOn = windowStart + SasWindow + SasWindow;

            return blobClient.GenerateSasUri(BlobSasPermissions.Read, expiresOn).ToString();
        }

        public async Task<Stream?> DownloadASync(string path, CancellationToken ct)
        {
            var container = await _containerProvider.GetContainerAsync(ct);

            try
            {
                var response = await container.GetBlobClient(path).DownloadStreamingAsync(cancellationToken: ct);
                return response.Value.Content;
            }
            catch (RequestFailedException ex) when (ex.ErrorCode == BlobErrorCode.BlobNotFound)
            {
                return null;
            }
        }

        private static string BuildBlobPath(string fileName, string folder, string? name)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            var blobName = $"{(string.IsNullOrWhiteSpace(name) ? Guid.NewGuid().ToString("N") : name.Trim())}{extension}";

            var prefix = folder.Replace('\\', '/').Trim('/');

            return string.IsNullOrEmpty(prefix) ? blobName : $"{prefix}/{blobName}";
        }
    }
}
