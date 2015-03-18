using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class DocumentTypeRepository:GenericRepository<DocumentType>, IDocumentTypeRepository
    {
        public DocumentTypeRepository(CmsDbContext context) : base(context)
        {
        }
    }
}
