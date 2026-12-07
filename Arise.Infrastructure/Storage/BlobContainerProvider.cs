using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;

namespace Arise.Infrastructure.Storage
{
    public class BlobContainerProvider
    {
        private const string SectionName = "BlobStorage";
        private readonly BlobContainerClient _containerClient;
        private readonly SemaphoreSlim _containerLock = new(1, 1);
        private volatile bool _containerReady;

        public BlobContainerProvider(IConfiguration configuration)
        {
            var connectionString = GetRequired(configuration, "ConnectionString");
            var containerName = GetRequired(configuration, "ContainerName");
            var blobServiceClient = new BlobServiceClient(connectionString);
            _containerClient = blobServiceClient.GetBlobContainerClient(containerName);
        }

        public BlobContainerClient Container => _containerClient;

        public async Task<BlobContainerClient> GetContainerAsync(CancellationToken ct)
        {
            if (_containerReady)
                return _containerClient;

            await _containerLock.WaitAsync(ct);
            try
            {
                if (!_containerReady)
                {
                    await _containerClient.CreateIfNotExistsAsync(PublicAccessType.None, cancellationToken: ct);
                    _containerReady = true;
                }
            }
            finally
            {
                _containerLock.Release();
            }

            return _containerClient;
        }

        private static string GetRequired(IConfiguration configuration, string key)
        {
            var value = configuration[$"{SectionName}:{key}"];

            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException($"Falta la configuración '{SectionName}:{key}'.");

            return value;
        }
    }
}
