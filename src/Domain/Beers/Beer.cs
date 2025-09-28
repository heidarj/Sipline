namespace Sipline.Domain.Beers;

public class Beer
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; private set; }
    public string? ExternalId { get; private set; }
    public string? Style { get; private set; }
    public double? Abv { get; private set; }

    public Beer(string name, string? externalId = null)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name required", nameof(name));
        Name = name.Trim();
        ExternalId = externalId;
    }
}
