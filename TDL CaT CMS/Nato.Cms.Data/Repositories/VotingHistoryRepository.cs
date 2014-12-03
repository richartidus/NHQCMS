using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class VotingHistoryRepository: EntityFrameworkRepositoryBase<VotingHistory,int>,IVotingHistoryRepository
    {
        public VotingHistoryRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}
