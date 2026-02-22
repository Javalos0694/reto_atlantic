using System.Text.Json;
using EventService.Application.Common.Interfaces;
using EventService.Domain;
using MediatR;

namespace EventService.Application.Events.Commands.CreateEvent;

public class CreateEventCommandHandler : IRequestHandler<CreateEventCommand, Guid>
{
    private const string EventsListCacheKey = "events:list:v1";
    private const string OutboxTypeEventCreated = "EventCreated";

    private readonly IEventRepository _eventRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOutboxStore _outboxStore;
    private readonly ICacheService _cacheService;

    public CreateEventCommandHandler(
        IEventRepository eventRepository,
        IUnitOfWork unitOfWork,
        IOutboxStore outboxStore,
        ICacheService cacheService)
    {
        _eventRepository = eventRepository;
        _unitOfWork = unitOfWork;
        _outboxStore = outboxStore;
        _cacheService = cacheService;
    }

    public async Task<Guid> Handle(CreateEventCommand request, CancellationToken cancellationToken)
    {
        var zonesData = request.Zones
            .Select(z => (z.Name, z.Price, z.Capacity))
            .ToList();

        var evt = Event.Create(request.Name, request.Date, request.Location, zonesData);

        await _eventRepository.AddAsync(evt, cancellationToken);

        var messageId = Guid.NewGuid();
        var occurredAt = DateTime.UtcNow;
        var payload = JsonSerializer.Serialize(new
        {
            MessageId = messageId,
            EventId = evt.Id,
            Name = evt.Name,
            OccurredAt = occurredAt,
            CorrelationId = (Guid?)null,
            Version = 1
        });
        await _outboxStore.AddAsync(messageId, OutboxTypeEventCreated, payload, occurredAt, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cacheService.RemoveAsync(EventsListCacheKey, cancellationToken);

        return evt.Id;
    }
}
