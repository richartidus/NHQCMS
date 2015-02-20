using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Data.NTDLIP.Repositiories
{
    public class ServiceRepository : EntityFrameworkRepositoryBase<Service, int>, IServiceRepository
    {
        public ServiceRepository(CmsDbContext dbContext) : base(dbContext)
        {
            
        }
    }
}
