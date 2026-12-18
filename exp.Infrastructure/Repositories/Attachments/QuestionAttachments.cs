using exp.Infrastructure.Context;
using exp.Infrastructure.Entities;
using exp.Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace exp.Infrastructure.Repositories.Attachments
{
    public class QuestionAttachments : GenericRepository<QuestionAnnex>, IQuestionAttachments
    {
        private readonly SurveyDBContext _surveyDBContext;
        public QuestionAttachments(SurveyDBContext context) : base(context)
        {
            _surveyDBContext = context;
        }

        public IQueryable<QuestionAnnex> GetAttachments()
        {
            return _surveyDBContext.QuestionAnnexes
                .Include(x => x.Annex)
                    .ThenInclude(x => x.AnnexTranslations)
                .Include(x => x.Question)
                    .ThenInclude(x => x.Section)
                        .ThenInclude(x => x.SurveyVersion);
        }
    }
}
