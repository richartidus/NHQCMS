using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Data.NTDLIP.Repositiories
{
    public class DataLinkImplementationPriorityRepository:EntityFrameworkRepositoryBase<DataLinkImplementationPriority>,IDataLinkImplementationPriorityRepository
    {
        public DataLinkImplementationPriorityRepository(CmsDbContext dbContext) : base(dbContext)
        {
            
        }
    }
}
