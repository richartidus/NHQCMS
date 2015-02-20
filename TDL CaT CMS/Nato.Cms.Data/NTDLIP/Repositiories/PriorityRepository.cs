using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Data.NTDLIP.Repositiories
{
    public class PriorityRepository:EntityFrameworkRepositoryBase<Priority,int>,IPriorityRepository
    {
        public PriorityRepository(CmsDbContext dbContext) : base(dbContext)
        {
            
        }
    }
}
