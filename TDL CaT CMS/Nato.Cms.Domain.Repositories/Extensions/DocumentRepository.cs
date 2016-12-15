using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extendsions methods targeting <see cref="GenericRepositories"/> of type <see cref="Document"/>
    /// </summary>
    public static class DocumentRepository
    {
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
            bool noTracking = false)
            where TDocument : Document
        {
            if (specificationBuilder == null)
            {
                specificationBuilder = new SpecificationBuilder<TDocument>(d => d.Archived == false);
            }
            else
            {
                specificationBuilder.AddAnd(d => d.Archived == false);
            }

            if (group != null)
            {
                specificationBuilder.AddAnd(document => document.Group.Id == group.Id);
            }

            specificationBuilder.AddAnd(document => document.Revisions.Any(r => r.Status == RevisionStatus.Approved));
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
