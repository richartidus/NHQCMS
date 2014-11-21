using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class VotingPeriodRepository:EntityFrameworkRepositoryBase<VotingPeriod,int>,IVotingPeriodRepository
    {
        public VotingPeriodRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}
