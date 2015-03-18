using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Data.NTDLIP.Repositiories
{
    public class PlatformRepository:GenericRepository<Platform>,IPlatformRepository
    {
        public PlatformRepository(CmsDbContext context) : base(context)
        {
            
        }
    }
}
