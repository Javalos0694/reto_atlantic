using BuildingBlocks.Contracts.Events;
using EventService.Application.Common.Interfaces;
using MassTransit;

namespace EventService.Infrastructure.Messaging;

public class EventCreatedPublisher : IEventCreatedPublisher
{
    private readonly IPublishEndpoint _publishEndpoint;

    public EventCreatedPublisher(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public async Task PublishAsync(Guid messageId, Guid eventId, string name, DateTime occurredAt, Guid? correlationId = null, CancellationToken cancellationToken = default)
    {
        var message = new EventCreated
        {
            MessageId = messageId,
            EventId = eventId,
            Name = name,
            OccurredAt = occurredAt,
            CorrelationId = correlationId,
            Version = 1
        };
        await _publishEndpoint.Publish(message, cancellationToken);
    }
}
