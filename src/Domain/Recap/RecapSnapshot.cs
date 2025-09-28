namespace Sipline.Domain.Recap;

public class RecapSnapshot
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid EventId { get; init; }
    public int Version { get; init; }
    public DateTimeOffset CreatedUtc { get; init; } = DateTimeOffset.UtcNow;
    public bool Final { get; init; }
    public string PayloadJson { get; init; } // serialized aggregates / lineup summary

    public RecapSnapshot(Guid eventId, int version, bool final, string payloadJson)
    {
        EventId = eventId;
        Version = version;
        Final = final;
        PayloadJson = payloadJson;
    }
}
