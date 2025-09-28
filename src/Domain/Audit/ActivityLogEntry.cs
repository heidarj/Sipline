namespace Sipline.Domain.Audit;

public class ActivityLogEntry
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid? EventId { get; init; }
    public Guid ActorUserId { get; init; }
    public string Action { get; init; }
    public string? MetadataJson { get; init; }
    public DateTimeOffset TimestampUtc { get; init; } = DateTimeOffset.UtcNow;

    public ActivityLogEntry(Guid actorUserId, string action, Guid? eventId = null, string? metadataJson = null)
    {
        ActorUserId = actorUserId;
        Action = action;
        EventId = eventId;
        MetadataJson = metadataJson;
    }
}
