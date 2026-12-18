using exp.Infrastructure.Entities;
using exp.Infrastructure.Repositories.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exp.Infrastructure.Repositories.AnswearOptions
{
    public interface IAnswearOptionRepository : IGenericRepository<AnswearOption>
    {
        IQueryable<AnswearOption> GetAnswersDetails();
    }
}
