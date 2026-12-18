using exp.Infrastructure.Context;
using exp.Infrastructure.Entities;
using exp.Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace exp.Infrastructure.Repositories.AnswearOptions
{
    public class AnswearOptionRepository : GenericRepository<AnswearOption>, IAnswearOptionRepository
    {
        private readonly SurveyDBContext _context;
        public AnswearOptionRepository(SurveyDBContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<AnswearOption> GetAnswersDetails()
        {
            return _context.AnswearOptions.Include(x => x.Question).Include(x => x.AnswearOptionTranslations);
        }
    }
}
