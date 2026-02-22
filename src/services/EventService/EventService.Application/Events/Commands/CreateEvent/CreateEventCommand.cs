using MediatR;

namespace EventService.Application.Events.Commands.CreateEvent;

public record CreateEventCommand(
    string Name,
    DateTime Date,
    string Location,
    IReadOnlyList<ZoneInput> Zones) : IRequest<Guid>;

public record ZoneInput(string Name, decimal Price, int Capacity);
