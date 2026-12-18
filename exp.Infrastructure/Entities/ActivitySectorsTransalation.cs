using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class ActivitySectorsTransalation
{
    public int Id { get; set; }

    public int ActivitySectorId { get; set; }

    public int LanguageId { get; set; }

    public string Name { get; set; } = null!;

    public string? Exemples { get; set; }

    public virtual ActivitySector ActivitySector { get; set; } = null!;

    public virtual Language Language { get; set; } = null!;
}
