using CloudPBX.Domain.Enums;

namespace CloudPBX.Domain.Entities;

public class IvrMenu : TenantEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? WelcomeAudioPath { get; private set; }
    public string? WelcomeText { get; private set; }
    public bool UseTts { get; private set; } = false;
    public string? TtsVoice { get; private set; }
    public int Timeout { get; private set; } = 5;
    public int MaxRetries { get; private set; } = 3;
    public string? TimeoutDestination { get; private set; }
    public string? InvalidDestination { get; private set; }
    public bool IsActive { get; private set; } = true;
    public string? DesignerJson { get; private set; }

    public ICollection<IvrOption> Options { get; private set; } = new List<IvrOption>();

    private IvrMenu() { }

    public static IvrMenu Create(Guid tenantId, string name, string? description = null)
    {
        var menu = new IvrMenu
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = description,
            CreatedAt = DateTime.UtcNow
        };
        menu.SetTenant(tenantId);
        return menu;
    }

    public void Update(string name, string? description, int timeout, int maxRetries)
    {
        Name = name;
        Description = description;
        Timeout = timeout;
        MaxRetries = maxRetries;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetAudio(string? audioPath, string? text, bool useTts, string? voice)
    {
        WelcomeAudioPath = audioPath;
        WelcomeText = text;
        UseTts = useTts;
        TtsVoice = voice;
    }

    public void SetDesignerJson(string json) => DesignerJson = json;
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}

public class IvrOption : TenantEntity
{
    public Guid IvrMenuId { get; private set; }
    public string Digit { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public IvrDestinationType DestinationType { get; private set; }
    public string? DestinationId { get; private set; }
    public string? DestinationNumber { get; private set; }
    public int SortOrder { get; private set; }

    public IvrMenu? IvrMenu { get; private set; }

    private IvrOption() { }

    public static IvrOption Create(Guid tenantId, Guid ivrMenuId, string digit,
        IvrDestinationType destinationType, string? destinationId, string? description = null)
    {
        var option = new IvrOption
        {
            Id = Guid.NewGuid(),
            IvrMenuId = ivrMenuId,
            Digit = digit,
            DestinationType = destinationType,
            DestinationId = destinationId,
            Description = description,
            CreatedAt = DateTime.UtcNow
        };
        option.SetTenant(tenantId);
        return option;
    }
}
