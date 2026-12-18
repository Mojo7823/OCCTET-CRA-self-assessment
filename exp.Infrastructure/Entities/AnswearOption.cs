using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class AnswearOption
{
    public int Id { get; set; }

    public int OrderIndex { get; set; }

    public int QuestionId { get; set; }

    public int? Value { get; set; }

    public string? ContentTag { get; set; }

    public virtual ICollection<AnswearOptionFollowupQuestion> AnswearOptionFollowupQuestions { get; set; } = new List<AnswearOptionFollowupQuestion>();

    public virtual ICollection<AnswearOptionTranslation> AnswearOptionTranslations { get; set; } = new List<AnswearOptionTranslation>();

    public virtual Question Question { get; set; } = null!;
}
