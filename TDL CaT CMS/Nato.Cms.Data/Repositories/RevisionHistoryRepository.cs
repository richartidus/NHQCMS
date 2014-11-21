using Nato.Cms.Data.Repositories.Interfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class RevisionHistoryRepository:EntityFrameworkRepositoryBase<RevisionHistory,int>,IRevisionHistoryRepository
    {
        public RevisionHistoryRepository(CmsDbContext dbContext) : base(dbContext)
        {
            
        }
    }
}
