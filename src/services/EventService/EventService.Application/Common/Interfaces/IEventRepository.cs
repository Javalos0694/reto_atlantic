using EventService.Domain;

namespace EventService.Application.Common.Interfaces;

public interface IEventRepository
{
    Task AddAsync(Event entity, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Event>> GetAllWithZonesAsync(CancellationToken cancellationToken = default);
}
