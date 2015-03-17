using System;
using System.Collections.Generic;
using System.Linq;
using LinqKit;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class DocumentRepository : EntityFrameworkRepositoryBase<Document, int>, IDocumentRepository
    {
        public DocumentRepository(CmsDbContext dbContext)
            : base(dbContext)
        {
        }

        public IEnumerable<TDocument> Get<TDocument>(bool includeArchive = false) where TDocument : Document
        {
            return m_DbContext.Set<TDocument>().Where(d => d.Archived.Equals(includeArchive)).ToList();
        }

        public TDocument Get<TDocument>(int id) where TDocument : Document
        {
            Document doc = base.Get(id);
            return (TDocument)doc;
        }

        /// <summary>
        /// Gets the published documents of specified type from the database
        /// </summary>
        /// <param name="group"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        /// <remarks>Being deprecated please use the GetPublished to get by type </remarks>
        public IEnumerable<Document> GetAllPublishedDocumentsOfTypeForGroup(int groupId, int typeId)
        {
            var publishedGroupDocuments = this.Get(
                document => document.Revisions.FirstOrDefault().Meeting.GroupId == groupId
                && document.Type.Id == typeId
                && document.Revisions.Any()
                );
            publishedGroupDocuments = publishedGroupDocuments
                .Where(document => document.GetPublishedRevisions().Any()
               );

            return publishedGroupDocuments;
        }

        /// <summary>
        /// Gets published documents for specified group
        /// </summary>
        /// <typeparam name="TDocument"></typeparam>
        /// <param name="group"></param>
        /// <param name="filter"></param>
        /// <returns></returns>
        public IEnumerable<TDocument> GetPublished<TDocument>(Group group) where TDocument : Document
        {
            IQueryable<TDocument> query = m_DbContext.Set<TDocument>().AsQueryable();
            
            
            var specBuilder = new SpecificationBuilder<TDocument>(d => d.Archived == false);
            specBuilder.AddAnd(d => d.Revisions.FirstOrDefault().Meeting.Group.Id == group.Id);
            specBuilder.AddAnd(d => d.Revisions.Any(r => r.Status == RevisionStatus.Approved));
            var specification = specBuilder.ToSpecification();

            return query.AsExpandable().Where(specification.Predicate).ToList();

        }
    }
}
