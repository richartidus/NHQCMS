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

        /// <summary>
        /// Returns all published documents for the specified group
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        IEnumerable<TDocument> GetPublished<TDocument>(Group group) where TDocument:Document; 

        /// <summary>
        /// Gets the document with the specified Id
        /// </summary>
        /// <typeparam name="TDocument"></typeparam>
        /// <param name="id"></param>
        /// <returns></returns>
        TDocument Get<TDocument>(int id) where TDocument : Document;
    }
}
