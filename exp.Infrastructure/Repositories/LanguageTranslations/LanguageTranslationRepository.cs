using exp.Infrastructure.Context;
using exp.Infrastructure.Entities;
using exp.Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace exp.Infrastructure.Repositories.LanguageTranslations
{
    public class LanguageTranslationRepository : GenericRepository<LanguageTranslation>, ILanguageTranslationRepository
    {
        private readonly SurveyDBContext _context;
        public LanguageTranslationRepository(SurveyDBContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<LanguageTranslation> GetAllLanguages()
        {
            return _context.LanguageTranslations.Include(x => x.Language);
        }
    }
}
