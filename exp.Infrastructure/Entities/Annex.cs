using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class Annex
{
    public int Id { get; set; }

    public DateTime CreatedDate { get; set; }

    public string CreatedBy { get; set; } = null!;

    public virtual ICollection<AnnexTranslation> AnnexTranslations { get; set; } = new List<AnnexTranslation>();

    public virtual ICollection<QuestionAnnex> QuestionAnnexes { get; set; } = new List<QuestionAnnex>();
}
