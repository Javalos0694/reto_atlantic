namespace NotificationService.Infrastructure.Persistence;

public class ProcessedMessage
{
    public Guid MessageId { get; set; }
    public DateTime ProcessedAt { get; set; }
    public string ConsumerName { get; set; } = "EventCreatedConsumer";
}
