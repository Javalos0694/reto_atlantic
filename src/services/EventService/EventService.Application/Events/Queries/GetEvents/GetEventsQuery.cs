using MediatR;

namespace EventService.Application.Events.Queries.GetEvents;

public record GetEventsQuery : IRequest<IReadOnlyList<EventDto>>;
