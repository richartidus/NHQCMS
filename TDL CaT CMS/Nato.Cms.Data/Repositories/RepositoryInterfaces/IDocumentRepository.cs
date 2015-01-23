using System.Collections.Generic;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    public interface IDocumentRepository : IBasicRepository<Document,int>
    {
        IEnumerable<TDocument> Get<TDocument>(bool includeArchive = false) where TDocument : Document;

        TDocument Get<TDocument>(int id) where TDocument : Document;
    }
}
