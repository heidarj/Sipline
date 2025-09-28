namespace Sipline.Domain.Config;

public class InstanceConfig
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Mode { get; private set; } = "PUBLIC"; // or PRIVATE_ORG
    public bool EnableContactSearch { get; private set; } = true;

    public void SetMode(string mode)
    {
        Mode = mode;
    }
}
