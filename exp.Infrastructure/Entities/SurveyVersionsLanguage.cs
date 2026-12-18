using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class SurveyVersionsLanguage
{
    public int Id { get; set; }

    public int SurveyVersionId { get; set; }

    public int LanguageId { get; set; }

    public bool IsPublished { get; set; }

    public virtual Language Language { get; set; } = null!;

    public virtual SurveyVersion SurveyVersion { get; set; } = null!;
}
