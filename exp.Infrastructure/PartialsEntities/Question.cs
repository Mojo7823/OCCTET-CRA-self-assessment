namespace exp.Infrastructure.Entities;

public partial class Question
{
    public QuestionTranslation? Translation
            => QuestionTranslations?.SingleOrDefault();

    public string? Description
        => Translation?.Description;

    public string? Text
        => Translation?.Name;
}

