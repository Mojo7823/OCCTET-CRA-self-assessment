using exp.Infrastructure.Context;
using exp.Infrastructure.Entities;
using exp.Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace exp.Infrastructure.Repositories.ActivitySectors
{
    public class ActivitySectorRepository : GenericRepository<ActivitySector>, IActivitySectorRepository
    {
        private readonly SurveyDBContext _context;
        public ActivitySectorRepository(SurveyDBContext context) : base(context) 
        {
            _context = context;
        }

        public IQueryable<ActivitySector> GetAll()
        {
            return _context.ActivitySectors
                .Include(x => x.InverseActivitySectorNavigation)
                    .ThenInclude(x => x.ActivitySectorsTransalations)
                .Include(x => x.ActivitySectorsTransalations);
        }
    }
}
