using exp.Infrastructure.Entities;
using exp.Infrastructure.Repositories.Generic;

namespace exp.Infrastructure.Repositories.LanguageTranslations
{
    public interface ILanguageTranslationRepository : IGenericRepository<LanguageTranslation>
    {
        IQueryable<LanguageTranslation> GetAllLanguages();
    }
}
