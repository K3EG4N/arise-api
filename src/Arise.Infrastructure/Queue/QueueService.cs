using Arise.Application.Interfaces.Services;
using Azure.Storage.Queues;
using Microsoft.Extensions.Configuration;

namespace Arise.Infrastructure.Queue
{
    public class QueueService : IQueueService
    {
        private readonly QueueServiceClient _client;

        public QueueService(IConfiguration configuration)
        {
            var connectionString = configuration["BlobStorage:ConnectionString"] ?? throw new InvalidOperationException("Falta la configuración.");

            _client = new QueueServiceClient(connectionString, new QueueClientOptions
            {
                MessageEncoding = QueueMessageEncoding.Base64
            });
        }

        public async Task SendAsync(string queueName, string message, CancellationToken ct)
        {
            var queue = _client.GetQueueClient(queueName);

            await queue.CreateIfNotExistsAsync(cancellationToken: ct);
            await queue.SendMessageAsync(message, ct);
        }
    }
}
