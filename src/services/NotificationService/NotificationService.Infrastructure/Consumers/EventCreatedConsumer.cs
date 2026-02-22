using BuildingBlocks.Contracts.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NotificationService.Infrastructure.Persistence;

namespace NotificationService.Infrastructure.Consumers;

public class EventCreatedConsumer : IConsumer<EventCreated>
{
    private readonly NotificationDbContext _db;
    private readonly ILogger<EventCreatedConsumer> _logger;

    public EventCreatedConsumer(NotificationDbContext db, ILogger<EventCreatedConsumer> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<EventCreated> context)
    {
        var messageId = context.Message.MessageId;

        try
        {
            await _db.ProcessedMessages.AddAsync(new ProcessedMessage
            {
                MessageId = messageId,
                ProcessedAt = DateTime.UtcNow,
                ConsumerName = nameof(EventCreatedConsumer)
            }, context.CancellationToken);
            await _db.SaveChangesAsync(context.CancellationToken);
        }
        catch (DbUpdateException ex) when (IsDuplicateKey(ex))
        {
            _logger.LogInformation("MessageId {MessageId} already processed (idempotent skip).", messageId);
            return;
        }

        var msg = context.Message;
        _logger.LogInformation(
            "EventCreated processed: EventId={EventId}, Name={Name}, OccurredAt={OccurredAt}. Notification sent (simulated).",
            msg.EventId, msg.Name, msg.OccurredAt);
    }

    private static bool IsDuplicateKey(DbUpdateException ex)
    {
        var msg = ex.InnerException?.Message ?? "";
        return msg.Contains("2627") || msg.Contains("unique", StringComparison.OrdinalIgnoreCase) || msg.Contains("duplicate", StringComparison.OrdinalIgnoreCase);
    }
}
