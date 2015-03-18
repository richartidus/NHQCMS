using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class DocumentNumberComponentOrderingRepository:EntityFrameworkRepositoryBase<DocumentNumberComponentOrdering>,IDocumentNumberComponentOrderingRepository
    {
        public DocumentNumberComponentOrderingRepository(CmsDbContext dbContext) : base(dbContext)
        {
        }
    }
}
