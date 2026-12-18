using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class QuestionTranslation
{
    public int Id { get; set; }

    public int QuestionId { get; set; }

    public int LanguageId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public virtual Language Language { get; set; } = null!;

    public virtual Question Question { get; set; } = null!;
}
