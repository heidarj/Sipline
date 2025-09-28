namespace Sipline.Domain.Invites;

public class InviteToken
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid EventId { get; init; }
    public string Token { get; private set; }
    public DateTimeOffset CreatedUtc { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ExpiresUtc { get; private set; }
    public bool Revoked { get; private set; }

    public InviteToken(Guid eventId, string token, DateTimeOffset? expiresUtc = null)
    {
        EventId = eventId;
        Token = token;
        ExpiresUtc = expiresUtc;
    }

    public void Revoke() => Revoked = true;
}
