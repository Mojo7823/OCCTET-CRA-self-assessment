using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class SurveyVersion
{
    public int Id { get; set; }

    public double Version { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? PublishedBy { get; set; }

    public DateTime? PublishedOn { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public bool IsPublished { get; set; }

    public int SurveyId { get; set; }

    public string? JsonResult { get; set; }

    public virtual ICollection<OrganisationSurvey> OrganisationSurveys { get; set; } = new List<OrganisationSurvey>();

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    public virtual ICollection<Section> Sections { get; set; } = new List<Section>();

    public virtual Survey Survey { get; set; } = null!;

    public virtual ICollection<SurveyVersionsLanguage> SurveyVersionsLanguages { get; set; } = new List<SurveyVersionsLanguage>();
}
