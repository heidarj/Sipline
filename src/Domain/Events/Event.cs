namespace Sipline.Domain.Events;

public enum EventStatus { Draft, Active, Closed }
public enum EventMode { Free, Guided }

public class Event
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public int Version { get; private set; } = 1; // increments on reopen
    public EventStatus Status { get; private set; } = EventStatus.Draft;
    public EventMode Mode { get; private set; } = EventMode.Free;
    public DateTimeOffset CreatedUtc { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ClosedUtc { get; private set; }

    // Basic invariants for future expansion
    public void Activate()
    {
        if (Status != EventStatus.Draft) throw new InvalidOperationException("Only draft can activate");
        Status = EventStatus.Active;
    }

    public void SwitchMode(EventMode target)
    {
        if (Status == EventStatus.Closed) throw new InvalidOperationException("Cannot switch mode after close");
        if (Mode != target) Mode = target;
    }

    public void Close()
    {
        if (Status == EventStatus.Closed) return;
        Status = EventStatus.Closed;
        ClosedUtc = DateTimeOffset.UtcNow;
    }

    public void Reopen()
    {
        if (Status != EventStatus.Closed) throw new InvalidOperationException("Only closed can reopen");
        Status = EventStatus.Active;
        Version += 1;
        ClosedUtc = null;
    }
}
