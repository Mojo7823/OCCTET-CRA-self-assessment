namespace exp.Infrastructure.Entities;

public partial class AnswearOption
{
    public AnswearOptionTranslation? Translation
            => AnswearOptionTranslations?.SingleOrDefault();

    public string? Text
        => Translation?.Text;
    public string? Explanations
        => Translation?.Explanations;
    public string? Recommendation
        => Translation?.Recommendation;

}

