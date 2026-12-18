using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class SectionTranslation
{
    public int Id { get; set; }

    public int SectionId { get; set; }

    public int LanguageId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public virtual Language Language { get; set; } = null!;

    public virtual Section Section { get; set; } = null!;
}
