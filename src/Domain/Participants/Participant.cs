namespace Sipline.Domain.Participants;

public class Participant
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid EventId { get; init; }
    public Guid UserId { get; init; }
    public bool Approved { get; private set; }
    public bool Host { get; private set; }

    public Participant(Guid eventId, Guid userId, bool host = false)
    {
        EventId = eventId;
        UserId = userId;
        Host = host;
        Approved = host; // host auto-approved
    }

    public void Approve() => Approved = true;
}
