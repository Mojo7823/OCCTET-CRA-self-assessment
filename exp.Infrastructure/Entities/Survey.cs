using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class Survey
{
    public int Id { get; set; }

    public int OrderIndex { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public int SurveyTypeId { get; set; }

    public bool IsPublic { get; set; }

    public string? ContentTag { get; set; }

    public virtual ICollection<SurveyTranslation> SurveyTranslations { get; set; } = new List<SurveyTranslation>();

    public virtual SurveyType SurveyType { get; set; } = null!;

    public virtual ICollection<SurveyVersion> SurveyVersions { get; set; } = new List<SurveyVersion>();
}
