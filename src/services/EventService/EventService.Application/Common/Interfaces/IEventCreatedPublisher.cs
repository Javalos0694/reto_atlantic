namespace EventService.Application.Common.Interfaces;

public interface IEventCreatedPublisher
{
    Task PublishAsync(Guid messageId, Guid eventId, string name, DateTime occurredAt, Guid? correlationId = null, CancellationToken cancellationToken = default);
}
