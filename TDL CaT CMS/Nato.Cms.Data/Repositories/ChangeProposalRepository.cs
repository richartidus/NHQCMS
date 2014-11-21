using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class ChangeProposalRepository:EntityFrameworkRepositoryBase<ChangeProposal,int>,IChangeProposalRepository
    {
        public ChangeProposalRepository(CmsDbContext dbContext) : base(dbContext)
        {
            
        }
    }
}
