namespace EventService.Api.Models;

public record CreateEventRequest(
    string Name,
    DateTime Date,
    string Location,
    List<CreateZoneRequest> Zones);

public record CreateZoneRequest(string Name, decimal Price, int Capacity);
