using EventService.Application.Common.Interfaces;
using EventService.Domain;
using MediatR;

namespace EventService.Application.Events.Queries.GetEvents;

public class GetEventsQueryHandler : IRequestHandler<GetEventsQuery, IReadOnlyList<EventDto>>
{
    private const string EventsListCacheKey = "events:list:v1";
    private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(60);

    private readonly IEventRepository _eventRepository;
    private readonly ICacheService _cacheService;

    public GetEventsQueryHandler(IEventRepository eventRepository, ICacheService cacheService)
    {
        _eventRepository = eventRepository;
        _cacheService = cacheService;
    }

    public async Task<IReadOnlyList<EventDto>> Handle(GetEventsQuery request, CancellationToken cancellationToken)
    {
        var cached = await _cacheService.GetAsync<List<EventDto>>(EventsListCacheKey, cancellationToken);
        if (cached != null && cached.Count >= 0)
            return cached;

        var events = await _eventRepository.GetAllWithZonesAsync(cancellationToken);
        var dtos = events.Select(Map).ToList();

        await _cacheService.SetAsync(EventsListCacheKey, dtos, CacheTtl, cancellationToken);

        return dtos;
    }

    private static EventDto Map(Event evt)
    {
        return new EventDto(
            evt.Id,
            evt.Name,
            evt.Date,
            evt.Location,
            evt.Zones.Select(z => new ZoneDto(z.Id, z.Name, z.Price, z.Capacity)).ToList());
    }
}
