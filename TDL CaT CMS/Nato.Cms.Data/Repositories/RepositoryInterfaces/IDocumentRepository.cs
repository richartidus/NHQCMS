using System.Collections.Generic;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    public interface IDocumentRepository : IBasicRepository<Document,int>
    {
        IEnumerable<TDocument> Get<TDocument>(bool includeArchive = false) where TDocument : Document;

        /// <summary>
        /// Document me please!
        /// </summary>
        /// <param name="group"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        IEnumerable<Document> GetAllPublishedDocumentsOfTypeForGroup(int groupId, int typeId);

        TDocument Get<TDocument>(int id) where TDocument : Document;
    }
}
