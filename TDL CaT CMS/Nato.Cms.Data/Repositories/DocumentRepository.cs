using System;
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

        /// <summary>
        /// moar documentation purlease!
        /// </summary>
        /// <param name="group"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public IEnumerable<Document> GetAllPublishedDocumentsOfTypeForGroup(int groupId, int typeId)
        {
            //var publishedGroupDocuments = this.Get(
            //    document => document.Revisions.FirstOrDefault().Meeting.GroupId == groupId
            //    && document.DocumentTypeId == typeId
            //    && document.Revisions.Count() > 0
            //    );
            //publishedGroupDocuments = publishedGroupDocuments
            //    .Where(document => document.GetPublishedRevisions().Count() > 0
            //   );

            //return publishedGroupDocuments;
            throw new NotImplementedException();
        }
    }
}
