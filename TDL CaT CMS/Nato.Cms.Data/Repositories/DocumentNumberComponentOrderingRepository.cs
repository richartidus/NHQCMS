using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    class DocumentNumberComponentOrderingRepository:EntityFrameworkRepositoryBase<DocumentNumberComponentOrdering,int>,IDocumentNumberComponentOrderingRepository
    {
        public DocumentNumberComponentOrderingRepository(CmsDbContext dbContext) : base(dbContext)
        {
        }
    }
}
