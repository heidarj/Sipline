namespace Sipline.Domain.Lineup;

public class LineupItem
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid EventId { get; init; }
    public Guid BeerId { get; init; }
    public int Order { get; private set; }
    public bool Active { get; private set; }
    public bool SoftDeleted { get; private set; }

    public LineupItem(Guid eventId, Guid beerId, int order)
    {
        EventId = eventId;
        BeerId = beerId;
        Order = order;
    }

    public void Activate()
    {
        if (SoftDeleted) throw new InvalidOperationException("Cannot activate deleted item");
        Active = true;
    }

    public void Deactivate() => Active = false;

    public void SoftDelete()
    {
        SoftDeleted = true;
        Active = false;
    }
}
