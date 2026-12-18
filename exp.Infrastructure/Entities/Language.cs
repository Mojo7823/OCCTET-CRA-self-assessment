using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class Language
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Code { get; set; } = null!;

    public string? Icon { get; set; }

    public bool IsDefault { get; set; }

    public virtual ICollection<ActivitySectorsTransalation> ActivitySectorsTransalations { get; set; } = new List<ActivitySectorsTransalation>();

    public virtual ICollection<AnnexTranslation> AnnexTranslations { get; set; } = new List<AnnexTranslation>();

    public virtual ICollection<AnswearOptionTranslation> AnswearOptionTranslations { get; set; } = new List<AnswearOptionTranslation>();

    public virtual ICollection<AnswearTypeTranslation> AnswearTypeTranslations { get; set; } = new List<AnswearTypeTranslation>();

    public virtual ICollection<CountryTranslation> CountryTranslations { get; set; } = new List<CountryTranslation>();

    public virtual ICollection<LanguageTranslation> LanguageTranslationDisplaylanguages { get; set; } = new List<LanguageTranslation>();

    public virtual ICollection<LanguageTranslation> LanguageTranslationLanguages { get; set; } = new List<LanguageTranslation>();

    public virtual ICollection<QuestionTranslation> QuestionTranslations { get; set; } = new List<QuestionTranslation>();

    public virtual ICollection<SectionTranslation> SectionTranslations { get; set; } = new List<SectionTranslation>();

    public virtual ICollection<SurveyTranslation> SurveyTranslations { get; set; } = new List<SurveyTranslation>();

    public virtual ICollection<SurveyVersionsLanguage> SurveyVersionsLanguages { get; set; } = new List<SurveyVersionsLanguage>();
}
