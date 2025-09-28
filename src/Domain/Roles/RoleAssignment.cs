namespace Sipline.Domain.Roles;

public class RoleAssignment
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid UserId { get; init; }
    public string Role { get; init; }
    public DateTimeOffset GrantedUtc { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? RevokedUtc { get; private set; }

    public RoleAssignment(Guid userId, string role)
    {
        UserId = userId;
        Role = role;
    }

    public void Revoke()
    {
        if (RevokedUtc != null) return;
        RevokedUtc = DateTimeOffset.UtcNow;
    }
}
