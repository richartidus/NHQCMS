using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Data.NTDLIP.Repositiories
{
    public class DataLinkRepository : EntityFrameworkRepositoryBase<DataLink, int>, IDataLinkRepository
    {
        public DataLinkRepository(CmsDbContext dbContext) : base(dbContext)
        {

        }
    }
}
