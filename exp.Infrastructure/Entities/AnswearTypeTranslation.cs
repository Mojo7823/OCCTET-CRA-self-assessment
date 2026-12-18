using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class AnswearTypeTranslation
{
    public int Id { get; set; }

    public int AnswearTypeId { get; set; }

    public int LanguageId { get; set; }

    public string? Type { get; set; }

    public virtual AnswearType AnswearType { get; set; } = null!;

    public virtual Language Language { get; set; } = null!;
}
