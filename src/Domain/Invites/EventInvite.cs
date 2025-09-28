namespace Sipline.Domain.Invites;

public enum InviteStatus { Pending, Accepted, Revoked }

public class EventInvite
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid EventId { get; init; }
    public Guid InviteTokenId { get; init; }
    public Guid? UserId { get; private set; }
    public InviteStatus Status { get; private set; } = InviteStatus.Pending;

    public EventInvite(Guid eventId, Guid inviteTokenId)
    {
        EventId = eventId;
        InviteTokenId = inviteTokenId;
    }

    public void Accept(Guid userId)
    {
        if (Status != InviteStatus.Pending) throw new InvalidOperationException("Invite not pending");
        UserId = userId;
        Status = InviteStatus.Accepted;
    }

    public void Revoke()
    {
        if (Status == InviteStatus.Accepted) throw new InvalidOperationException("Cannot revoke accepted invite");
        Status = InviteStatus.Revoked;
    }
}
