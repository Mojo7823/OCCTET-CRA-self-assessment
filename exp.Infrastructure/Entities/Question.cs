using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class Question
{
    public int Id { get; set; }

    public int OrderIndex { get; set; }

    public int? SectionId { get; set; }

    public int SurveyVersionId { get; set; }

    public int AnswearTypeId { get; set; }

    public string? ContentTag { get; set; }

    public virtual ICollection<AnswearOptionFollowupQuestion> AnswearOptionFollowupQuestions { get; set; } = new List<AnswearOptionFollowupQuestion>();

    public virtual ICollection<AnswearOption> AnswearOptions { get; set; } = new List<AnswearOption>();

    public virtual AnswearType AnswearType { get; set; } = null!;

    public virtual ICollection<QuestionAnnex> QuestionAnnexes { get; set; } = new List<QuestionAnnex>();

    public virtual ICollection<QuestionTranslation> QuestionTranslations { get; set; } = new List<QuestionTranslation>();

    public virtual Section? Section { get; set; }

    public virtual ICollection<SurveyResponse> SurveyResponses { get; set; } = new List<SurveyResponse>();

    public virtual SurveyVersion SurveyVersion { get; set; } = null!;
}
