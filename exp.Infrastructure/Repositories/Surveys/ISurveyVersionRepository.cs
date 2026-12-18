using exp.Infrastructure.Entities;
using exp.Infrastructure.Repositories.Generic;

namespace exp.Infrastructure.Repositories.Surveys
{
    public interface ISurveyVersionRepository : IGenericRepository<SurveyVersion>
    {
        IQueryable<SurveyVersion> GetAll();
    }
}
