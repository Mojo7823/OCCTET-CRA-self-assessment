using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class SurveyType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Icon { get; set; }

    public string? JsonTemplate { get; set; }

    public bool IsDeleted { get; set; }

    public virtual ICollection<Survey> Surveys { get; set; } = new List<Survey>();
}
