using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Data.NTDLIP.Repositiories
{
    public class DataLinkRepository : GenericRepository<DataLink>, IDataLinkRepository
    {
        public DataLinkRepository(CmsDbContext context) : base(context)
        {

        }
    }
}
