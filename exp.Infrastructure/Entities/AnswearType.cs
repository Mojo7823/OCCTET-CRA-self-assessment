using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class AnswearType
{
    public int Id { get; set; }

    public string? Icon { get; set; }

    public string Type { get; set; } = null!;

    public virtual ICollection<AnswearTypeTranslation> AnswearTypeTranslations { get; set; } = new List<AnswearTypeTranslation>();

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
}
