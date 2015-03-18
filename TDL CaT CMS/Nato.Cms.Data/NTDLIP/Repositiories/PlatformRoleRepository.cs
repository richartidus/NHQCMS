using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Data.NTDLIP.Repositiories
{
    public class PlatformRoleRepository : EntityFrameworkRepositoryBase<PlatformRole>, IPlatformRoleRepository
    {
        public PlatformRoleRepository(CmsDbContext dbContext) : base(dbContext)
        {

        }
    }
}
