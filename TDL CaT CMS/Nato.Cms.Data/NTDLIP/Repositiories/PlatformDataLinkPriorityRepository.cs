using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Data.NTDLIP.Repositiories
{
    public class PlatformDataLinkPriorityRepository:EntityFrameworkRepositoryBase<DataLinkImplementationDetail,int>,IPlatformDataLinkPriorityRepository
    {
        public PlatformDataLinkPriorityRepository(CmsDbContext dbContext) : base(dbContext)
        {
            
        }
    }
}
