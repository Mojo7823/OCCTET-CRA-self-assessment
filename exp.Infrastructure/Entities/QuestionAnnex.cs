using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class QuestionAnnex
{
    public int Id { get; set; }

    public int QuestionId { get; set; }

    public int AnnexId { get; set; }

    public virtual Annex Annex { get; set; } = null!;

    public virtual Question Question { get; set; } = null!;
}
