using exp.Infrastructure.Context;
using exp.Infrastructure.Entities;
using exp.Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace exp.Infrastructure.Repositories.Surveys
{
    public class SurveyRepository : GenericRepository<Survey>, ISurveyRepository
    {
        private readonly SurveyDBContext _context;
        public SurveyRepository(SurveyDBContext context) : base(context)
        {
            _context = context;
        }
        public IQueryable<Survey> GetSurveys()
        {
            return _context.Surveys
                .Include(x => x.SurveyTranslations);
        }
        public IQueryable<Survey> GetAll()
        {
            return _context.Surveys
                .Include(x => x.SurveyType)
                .Include(x => x.SurveyTranslations)
                  .Include(x => x.SurveyVersions)
                    .ThenInclude(x =>x.Sections)
                        .ThenInclude(x => x.SectionTranslations)
                .Include(x => x.SurveyVersions)
                    .ThenInclude(s => s.Sections)
                         .ThenInclude(x => x.InverseParentSection)
                            .ThenInclude(sec => sec.Questions)
                                .ThenInclude(x => x.AnswearOptionFollowupQuestions)
                .Include(x => x.SurveyVersions)
                    .ThenInclude(s => s.Sections)
                         .ThenInclude(x => x.InverseParentSection)
                            .ThenInclude(sec => sec.SectionTranslations)
                  .Include(x => x.SurveyVersions)
                    .ThenInclude(s => s.Sections)
                      .ThenInclude(sec => sec.Questions)
                            .ThenInclude(x => x.QuestionTranslations)
                 .Include(x => x.SurveyVersions)
                    .ThenInclude(s => s.Sections)
                      .ThenInclude(sec => sec.Questions)
                            .ThenInclude (x => x.AnswearOptionFollowupQuestions)
                .Include(x => x.SurveyVersions)
                    .ThenInclude(s => s.Sections)
                      .ThenInclude(sec => sec.Questions)
                            .ThenInclude(x => x.AnswearOptions)
                                .ThenInclude(x => x.AnswearOptionTranslations)
                  .Include(x => x.SurveyVersions)
                    .ThenInclude(s => s.Sections)
                      .ThenInclude(sec => sec.Questions)
                          .ThenInclude(q => q.AnswearType)
                   .Include(x => x.SurveyVersions)
                    .ThenInclude(s => s.Sections)
                      .ThenInclude(sec => sec.Questions)
                          .ThenInclude(q => q.QuestionAnnexes)
                              .ThenInclude(qa => qa.Annex)
                                .ThenInclude(x => x.AnnexTranslations)
                .AsSplitQuery();
        }
        public IQueryable<Survey> GetSurveyVersions()
        {
            return _context.Surveys
                .Include(x => x.SurveyVersions)
                .Include(x => x.SurveyType)
                .Include(x => x.SurveyTranslations);
        }
    }
}
