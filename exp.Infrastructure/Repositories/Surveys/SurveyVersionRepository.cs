using exp.Infrastructure.Context;
using exp.Infrastructure.Entities;
using exp.Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace exp.Infrastructure.Repositories.Surveys
{
    public class SurveyVersionRepository : GenericRepository<SurveyVersion>, ISurveyVersionRepository
    {
        private readonly SurveyDBContext _surveyDBContext;
        public SurveyVersionRepository(SurveyDBContext surveyDBContext) : base(surveyDBContext)
        {
            _surveyDBContext = surveyDBContext;
        }

        public IQueryable<SurveyVersion> GetAll()
        {
            return _surveyDBContext.SurveyVersions.Include(x => x.Survey);
        }
    }
}
