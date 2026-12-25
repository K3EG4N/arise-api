namespace Arise.Application.Interfaces.Services
{
    public interface IQueueService
    {
        Task SendAsync(string queueName, string message, CancellationToken ct);
    }
}
