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
    /// Contains extensions to generic repository to make it a document owner repository
    /// </summary>
    public static class DocumentOwnerRepository
    {
        /// <summary>
        /// Returns only document owners of the specified type
        /// </summary>
        /// <typeparam name="TDocumentOwner"></typeparam>
        /// <param name="includeArchive"></param>
        /// <returns></returns>
        public static IEnumerable<TDocumentOwner> Get<TDocumentOwner>(this GenericRepository<DocumentOwner> repository, bool includeArchive = false)
            where TDocumentOwner : DocumentOwner
        {
            var allDocumentOwners = repository.Get();
            var filteredOwners = allDocumentOwners.OfType<TDocumentOwner>();
            return filteredOwners;
        }

        /// <summary>
        /// Gets the document owner of specified type
        /// </summary>
        /// <typeparam name="TDocumentOwner"></typeparam>
        /// <param name="repository"></param>
        /// <returns></returns>
        public static TDocumentOwner Get<TDocumentOwner>(this GenericRepository<DocumentOwner> repository, int id)
            where TDocumentOwner : DocumentOwner
        {
            var entity = repository.Get(id) as TDocumentOwner;

            if (entity == null)
                throw new EntityNotFoundException("An entity was found but wasn't of the correct type");
            return entity;
        }

    }
}



    
