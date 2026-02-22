using EventService.Domain.Exceptions;

namespace EventService.Domain;

public class Zone
{
    public Guid Id { get; private set; }
    public Guid EventId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int Capacity { get; private set; }

    private Zone() { }

    internal Zone(Guid id, Guid eventId, string name, decimal price, int capacity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Zone name cannot be empty.");
        if (price < 0)
            throw new DomainException("Zone price must be greater than or equal to zero.");
        if (capacity <= 0)
            throw new DomainException("Zone capacity must be greater than zero.");

        Id = id;
        EventId = eventId;
        Name = name.Trim();
        Price = price;
        Capacity = capacity;
    }

    public static Zone Create(Guid eventId, string name, decimal price, int capacity)
    {
        return new Zone(Guid.NewGuid(), eventId, name, price, capacity);
    }
}
