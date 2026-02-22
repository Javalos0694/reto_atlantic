using EventService.Domain.Exceptions;

namespace EventService.Domain;

public class Event
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateTime Date { get; private set; }
    public string Location { get; private set; } = string.Empty;
    private readonly List<Zone> _zones = new();
    public IReadOnlyList<Zone> Zones => _zones.AsReadOnly();

    private Event() { }

    private Event(Guid id, string name, DateTime date, string location)
    {
        Id = id;
        Name = name;
        Date = date;
        Location = location;
    }

    internal static Event Load(Guid id, string name, DateTime date, string location, List<Zone> zones)
    {
        var evt = new Event(id, name, date, location);
        foreach (var z in zones)
            evt._zones.Add(z);
        return evt;
    }

    public static Event Create(string name, DateTime date, string location, IReadOnlyList<(string Name, decimal Price, int Capacity)> zonesData)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Event name cannot be empty.");
        if (string.IsNullOrWhiteSpace(location))
            throw new DomainException("Event location cannot be empty.");
        if (zonesData == null || zonesData.Count == 0)
            throw new DomainException("Event must have at least one zone.");

        var evt = new Event(Guid.NewGuid(), name.Trim(), date, location.Trim());

        foreach (var z in zonesData)
        {
            var zone = Zone.Create(evt.Id, z.Name, z.Price, z.Capacity);
            evt._zones.Add(zone);
        }

        return evt;
    }
}
