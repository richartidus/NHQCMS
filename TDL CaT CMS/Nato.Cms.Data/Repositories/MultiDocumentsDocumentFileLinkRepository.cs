using Nato.Cms.Data.Repositories.Interfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class MultiDocumentsDocumentFileLinkRepository:EntityFrameworkRepositoryBase<MultiDocumentsDocumentFileLink,int>, IMultiDocumentsDocumentFileLinkRepository
    {
        public MultiDocumentsDocumentFileLinkRepository(CmsDbContext dbContext) : base(dbContext)
        {
            
        }
    }
}
