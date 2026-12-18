namespace exp.Infrastructure.Entities;

public partial class ActivitySector
{
    public ActivitySectorsTransalation? Translation
            => ActivitySectorsTransalations?.SingleOrDefault();

    public string? Name
        => Translation?.Name;
    public string? Exemples
        => Translation?.Exemples;
}

