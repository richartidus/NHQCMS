using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Data.NTDLIP.Repositiories
{
    public class PlatformVersionRepository:EntityFrameworkRepositoryBase<PlatformVersion,int>,IPlatformVersionRepository
    {
        public PlatformVersionRepository(CmsDbContext dbContext) : base(dbContext)
        {
            
        }
    }
}
