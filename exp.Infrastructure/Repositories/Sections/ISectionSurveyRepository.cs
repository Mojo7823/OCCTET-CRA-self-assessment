using exp.Infrastructure.Entities;
using exp.Infrastructure.Repositories.Generic;

namespace exp.Infrastructure.Repositories.Sections
{
    public interface ISectionSurveyRepository : IGenericRepository<Section>
    {
        public IQueryable<Section> GetAll();
        public IQueryable<Section> GetDetails();
    }
}
