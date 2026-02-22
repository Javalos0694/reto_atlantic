namespace BuildingBlocks.Contracts.Events;

public record EventCreated
{
    public Guid MessageId { get; init; }
    public Guid EventId { get; init; }
    public string Name { get; init; } = string.Empty;
    public DateTime OccurredAt { get; init; }
    public Guid? CorrelationId { get; init; }
    public int Version { get; init; } = 1;
}
