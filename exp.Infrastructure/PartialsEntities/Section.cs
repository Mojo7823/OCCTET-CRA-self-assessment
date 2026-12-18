namespace exp.Infrastructure.Entities;

public partial class Section
{
    public SectionTranslation? Translation
              => SectionTranslations?.SingleOrDefault();

    public string? Description
        => Translation?.Description;

    public string? Text
        => Translation?.Name;
}
