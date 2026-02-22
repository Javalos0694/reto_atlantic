namespace EventService.Application.Events.Queries.GetEvents;

public record EventDto(
    Guid Id,
    string Name,
    DateTime Date,
    string Location,
    IReadOnlyList<ZoneDto> Zones);

public record ZoneDto(Guid Id, string Name, decimal Price, int Capacity);
