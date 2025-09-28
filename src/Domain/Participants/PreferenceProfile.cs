namespace Sipline.Domain.Participants;

public class PreferenceProfile
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid UserId { get; init; }
    public Dictionary<string,string> Tags { get; private set; } = new();

    public PreferenceProfile(Guid userId)
    {
        UserId = userId;
    }

    public void SetTag(string key, string value)
    {
        if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("Key required", nameof(key));
        Tags[key] = value;
    }
}
