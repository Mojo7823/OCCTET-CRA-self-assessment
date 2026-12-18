using exp.Infrastructure.Context;
using exp.Infrastructure.Entities;
using exp.Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace exp.Infrastructure.Repositories.Sections
{
    public class SectionSurveyRepository : GenericRepository<Section>, ISectionSurveyRepository
    {
        private readonly SurveyDBContext _surveyDBContext;
        public SectionSurveyRepository(SurveyDBContext context) : base(context) 
        {
            _surveyDBContext = context; 
        }

        public IQueryable<Section> GetAll()
        {
            return _surveyDBContext.Sections
                .Include(x => x.SectionTranslations)
                .Include(x => x.InverseParentSection)   
                    .ThenInclude(x => x.Questions)
                        .ThenInclude(x => x.AnswearOptionFollowupQuestions)
                .Include(x => x.Questions)
                    .ThenInclude(x => x.AnswearOptions)
                .Include(x => x.Questions)
                    .ThenInclude(x => x.AnswearOptionFollowupQuestions)
                .Include(x => x.SurveyVersion)
                    .ThenInclude(x => x.Survey);
        }
        public IQueryable<Section> GetDetails()
        {
            return _surveyDBContext.Sections
                .Include(x => x.SectionTranslations)
                .Include(x => x.SurveyVersion);
        }
    }
}
