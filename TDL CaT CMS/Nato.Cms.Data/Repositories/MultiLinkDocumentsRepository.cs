using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class MultiLinkDocumentsRepository : EntityFrameworkRepositoryBase<MultiLinkDocuments, int>, IMultiLinkDocumentsRepository
    {
        public MultiLinkDocumentsRepository(CmsDbContext dbContext) : base(dbContext)
        {
        }
    }
}
