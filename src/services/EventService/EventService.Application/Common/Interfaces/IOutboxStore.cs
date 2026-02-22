namespace EventService.Application.Common.Interfaces;

public interface IOutboxStore
{
    Task AddAsync(Guid messageId, string type, string payload, DateTime occurredAt, CancellationToken cancellationToken = default);
}
