using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        public static IEnumerable<Document> GetAllPublishedDocumentsOfTypeForGroup(this GenericRepository<Document>repository,int groupId, int typeId)
        {
            var publishedGroupDocuments = repository.Get(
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
        public static IEnumerable<TDocument> GetPublished<TDocument>(this  GenericRepository<TDocument> repository ,Group group) where TDocument : Document
        {
            var specBuilder = new SpecificationBuilder<TDocument>(d => d.Archived == false);
            specBuilder.AddAnd(d => d.Revisions.FirstOrDefault().Meeting.Group.Id == group.Id);
            specBuilder.AddAnd(d => d.Revisions.Any(r => r.Status == RevisionStatus.Approved));
            var specification = specBuilder.ToSpecification();

            return repository.Get(specification.Predicate).ToList();

        }

    }
}
