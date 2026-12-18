namespace exp.Infrastructure.Entities;

public partial class Annex
{
    public AnnexTranslation? Translation
               => AnnexTranslations?.SingleOrDefault();

    public string? Description
        => Translation?.Content;

    public string? Name
        => Translation?.Name;
}

