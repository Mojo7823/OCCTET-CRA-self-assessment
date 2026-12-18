namespace exp.Infrastructure.Entities;

public partial class Country
{
    public CountryTranslation? Translation
            => CountryTranslations?.SingleOrDefault();

    public string? Name
        => Translation?.Name;
}

