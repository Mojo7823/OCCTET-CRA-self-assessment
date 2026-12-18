using System;
using System.Collections.Generic;

namespace exp.Infrastructure.Entities;

public partial class LanguageTranslation
{
    public int Id { get; set; }

    public int Languageid { get; set; }

    public int Displaylanguageid { get; set; }

    public string Name { get; set; } = null!;

    public virtual Language Displaylanguage { get; set; } = null!;

    public virtual Language Language { get; set; } = null!;
}
