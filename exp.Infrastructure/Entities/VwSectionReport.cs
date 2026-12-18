using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class VwSectionReport
{
    public int? Id { get; set; }

    public string? Response { get; set; }

    public string? QuestionContentTag { get; set; }

    public int? QuestionId { get; set; }

    public int? OrganisationSurveyId { get; set; }

    public int? SurveyVersionId { get; set; }

    public int? CountryId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? CompanySize { get; set; }

    public int? OrganisationId { get; set; }

    public int? ActivitySectorId { get; set; }

    public string? Result { get; set; }

    public string? SurveyContentTag { get; set; }

    public string? JsonResult { get; set; }
}
