using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class DocumentRepository:EntityFrameworkRepositoryBase<Document,int>,IDocumentRepository
    {
        public DocumentRepository(CmsDbContext dbContext) : base(dbContext)
        {
        }

        public IEnumerable<TDocument> Get<TDocument>(bool includeArchive = false) where TDocument : Document
        {
            return m_DbContext.Set<TDocument>().Where(d => d.Archived.Equals(includeArchive)).ToList();
        }

        public TDocument Get<TDocument>(int id) where TDocument : Document
        {
            Document doc = base.Get(id);
            return (TDocument) doc;
        }
    }
}
