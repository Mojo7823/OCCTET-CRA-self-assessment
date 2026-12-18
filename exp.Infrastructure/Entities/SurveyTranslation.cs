using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class SurveyTranslation
{
    public int Id { get; set; }

    public int SurveyId { get; set; }

    public int LanguageId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string? Image { get; set; }

    public virtual Language Language { get; set; } = null!;

    public virtual Survey Survey { get; set; } = null!;
}
