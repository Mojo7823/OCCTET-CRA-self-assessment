using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class AnswearOptionFollowupQuestion
{
    public int Id { get; set; }

    public int AnswearOptionId { get; set; }

    public int QuestionId { get; set; }

    public virtual AnswearOption AnswearOption { get; set; } = null!;

    public virtual Question Question { get; set; } = null!;
}
