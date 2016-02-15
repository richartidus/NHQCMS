using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extendsions methods targeting <see cref="GenericRepositories"/> of type <see cref="Document"/> 
    /// </summary>
    public static class DocumentRepository
    {
        /// <summary>
        ///Returns publisehd documents of specified type for a given group
        /// </summary>
        /// <param name="group"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static IEnumerable<Document> GetAllPublishedDocumentsOfTypeForGroup(
            this GenericRepository<Document> repository, 
            int groupId, 
            int typeId)
        {
            var publishedGroupDocuments = repository.Get(
                document => document.Revisions.FirstOrDefault().Meeting.GroupId == groupId
                            && document.Type.Id == typeId
                            && document.Revisions.Any()
                );
            publishedGroupDocuments = publishedGroupDocuments
                .Where(
                    document => document.GetPublishedRevisions().Any()
                );

            return publishedGroupDocuments;
        }

        /// <summary>
        /// Gets published documents for specified group
        /// </summary>
        /// <typeparam name="TDocument"></typeparam>
        /// <param name="repository">Repository being extended</param>
        /// <param name="group">Group to get published documents for</param>
        /// <param name="specificationBuilder">Optional additional filtering options</param>
        /// <param name="includeProperties">Comma separated list of properties of the object to eager load</param>
        /// <param name="noTracking">Whether the changes to the retrieved objects should be tracked</param>
        /// <returns></returns>
        public static IEnumerable<TDocument> GetPublished<TDocument>(
            this GenericRepository<TDocument> repository, 
            Group group, 
            SpecificationBuilder<TDocument> specificationBuilder = null, 
            string includeProperties = null, 
            bool noTracking = false) where TDocument : Document
        {
            if (specificationBuilder == null)
            {
                specificationBuilder = new SpecificationBuilder<TDocument>(d => d.Archived == false);
            }
            else
            {
                specificationBuilder.AddAnd(d => d.Archived == false);
            }

            specificationBuilder.AddAnd(d => d.Revisions.FirstOrDefault().Meeting.Group.Id == group.Id);
            specificationBuilder.AddAnd(d => d.Revisions.Any(r => r.Status == RevisionStatus.Approved));
            var specification = specificationBuilder.ToSpecification();

            var results = default(IEnumerable<TDocument>);

            if (includeProperties != null)
            {
                results = repository.Get(specification.Predicate, includeProperties, noTracking: noTracking);
            }
            else
            {
                results = repository.Get(specification.Predicate, noTracking: noTracking);
            }

            return results.ToList();
        }
    }
}
