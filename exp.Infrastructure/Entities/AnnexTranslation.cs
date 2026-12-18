using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class AnnexTranslation
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Content { get; set; }

    public int LanguageId { get; set; }

    public int AnnexId { get; set; }

    public virtual Annex Annex { get; set; } = null!;

    public virtual Language Language { get; set; } = null!;
}
