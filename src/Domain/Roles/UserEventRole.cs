namespace Sipline.Domain.Roles;

public enum SystemRole { EventCreator, Admin }

public class UserEventRole
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid UserId { get; init; }
    public Guid EventId { get; init; }
    public string Role { get; init; }

    public UserEventRole(Guid userId, Guid eventId, string role)
    {
        UserId = userId;
        EventId = eventId;
        Role = role;
    }
}
