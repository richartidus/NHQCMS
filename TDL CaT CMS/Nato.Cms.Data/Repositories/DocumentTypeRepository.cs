using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class DocumentTypeRepository:EntityFrameworkRepositoryBase<DocumentType,int>, IDocumentTypeRepository
    {
        public DocumentTypeRepository(CmsDbContext dbContext) : base(dbContext)
        {
        }
    }
}
