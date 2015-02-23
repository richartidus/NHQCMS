using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Data.NTDLIP.Repositiories
{
    public class PlatformRepository:EntityFrameworkRepositoryBase<Platform,int>,IPlatformRepository
    {
        public PlatformRepository(CmsDbContext dbContext) : base(dbContext)
        {
            
        }
    }
}
