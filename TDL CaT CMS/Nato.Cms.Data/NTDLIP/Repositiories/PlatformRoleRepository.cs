using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Data.NTDLIP.Repositiories
{
    public class PlatformRoleRepository : GenericRepository<PlatformRole>, IPlatformRoleRepository
    {
        public PlatformRoleRepository(CmsDbContext context) : base(context)
        {

        }
    }
}
