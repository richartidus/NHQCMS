using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class DocumentFileRepository:EntityFrameworkRepositoryBase<DocumentFile,int>,IDocumentFileRepository
    {
        public DocumentFileRepository(CmsDbContext dbContext) : base(dbContext)
        {
        }
    }
}
