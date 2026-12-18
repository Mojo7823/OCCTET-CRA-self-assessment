using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class Section
{
    public int Id { get; set; }

    public int OrderIndex { get; set; }

    public int SurveyVersionId { get; set; }

    public int? ParentSectionId { get; set; }

    public string? ContentTag { get; set; }

    public virtual ICollection<Section> InverseParentSection { get; set; } = new List<Section>();

    public virtual Section? ParentSection { get; set; }

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    public virtual ICollection<SectionTranslation> SectionTranslations { get; set; } = new List<SectionTranslation>();

    public virtual SurveyVersion SurveyVersion { get; set; } = null!;
}
