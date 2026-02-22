namespace EventService.Api.Models;

public record EventDto(
    Guid Id,
    string Name,
    DateTime Date,
    string Location,
    List<ZoneDto> Zones);

public record ZoneDto(Guid Id, string Name, decimal Price, int Capacity);
