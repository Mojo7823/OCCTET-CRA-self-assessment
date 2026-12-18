using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class AnswearOptionTranslation
{
    public int Id { get; set; }

    public int AnswearOptionId { get; set; }

    public int LanguageId { get; set; }

    public string? Text { get; set; }

    public string? Explanations { get; set; }

    public string? Recommendation { get; set; }

    public virtual AnswearOption AnswearOption { get; set; } = null!;

    public virtual Language Language { get; set; } = null!;
}
