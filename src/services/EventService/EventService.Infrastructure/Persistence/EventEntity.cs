namespace EventService.Infrastructure.Persistence;

public class EventEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Location { get; set; } = string.Empty;
    public List<ZoneEntity> Zones { get; set; } = new();
}
