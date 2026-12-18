using exp.Infrastructure.Entities;
using exp.Infrastructure.Repositories.Generic;

namespace exp.Infrastructure.Repositories.Attachments
{
    public interface IQuestionAttachments : IGenericRepository<QuestionAnnex>
    {
        public IQueryable<QuestionAnnex> GetAttachments();
    }
}
