using EventService.Application.Common.Interfaces;

namespace EventService.Infrastructure.Persistence;

public class OutboxStore : IOutboxStore
{
    private readonly EventDbContext _db;

    public OutboxStore(EventDbContext db)
    {
        _db = db;
    }

    public Task AddAsync(Guid messageId, string type, string payload, DateTime occurredAt, CancellationToken cancellationToken = default)
    {
        _db.OutboxMessages.Add(new OutboxMessage
        {
            MessageId = messageId,
            Type = type,
            Payload = payload,
            OccurredAt = occurredAt,
            ProcessedAt = null
        });
        return Task.CompletedTask;
    }
}
