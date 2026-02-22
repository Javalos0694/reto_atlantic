using EventService.Application.Common.Interfaces;
using EventService.Domain;
using Microsoft.EntityFrameworkCore;

namespace EventService.Infrastructure.Persistence;

public class EventRepository : IEventRepository
{
    private readonly EventDbContext _db;

    public EventRepository(EventDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Event entity, CancellationToken cancellationToken = default)
    {
        var eventEntity = new EventEntity
        {
            Id = entity.Id,
            Name = entity.Name,
            Date = entity.Date,
            Location = entity.Location,
            Zones = entity.Zones
                .Select(z => new ZoneEntity
                {
                    Id = z.Id,
                    EventId = z.EventId,
                    Name = z.Name,
                    Price = z.Price,
                    Capacity = z.Capacity
                })
                .ToList()
        };
        await _db.Events.AddAsync(eventEntity, cancellationToken);
    }

    public async Task<IReadOnlyList<Event>> GetAllWithZonesAsync(CancellationToken cancellationToken = default)
    {
        var list = await _db.Events.Include(e => e.Zones).OrderBy(e => e.Date).ToListAsync(cancellationToken);
        return list.Select(MapToDomain).ToList();
    }

    private static Event MapToDomain(EventEntity e)
    {
        var zones = e.Zones
            .Select(z => new Zone(z.Id, z.EventId, z.Name, z.Price, z.Capacity))
            .ToList();
        return Event.Load(e.Id, e.Name, e.Date, e.Location, zones);
    }
}
