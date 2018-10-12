using System.Collections.Generic;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    /// <summary>
    /// Service interface for <see cref="DocumentOwnerService"/>.
    /// </summary>
    /// <typeparam name="T">The document owner.</typeparam>
    public interface IDocumentOwnerService<T> : IBaseDbEntityService<T>
        where T : DocumentOwner
    {
        /// <summary>
        /// Create a new <see cref="DocumentOwner"/>, with associated SharePoint site.
        /// </summary>
        /// <param name="documentOwner">The <see cref="DocumentOwner"/> to save.</param>
        void Create(T documentOwner);

        /// <summary>
        /// Updates a <see cref="DocumentOwner"/>, with associated SharePoint site.
        /// </summary>
        /// <param name="documentOwner">The <see cref="DocumentOwner"/> to update.</param>
        /// <param name="currentName">The current name of <see cref="DocumentOwner"/>.</param>
        void Update(T documentOwner, string currentName);

        /// <summary>
        /// Method for getting all the <see cref="DocumentOwner"/>s for voting.
        /// </summary>
        /// <returns><see cref="DocumentOwner"/>s for voting.</returns>
        IEnumerable<DocumentOwner> GetOwnersForVoting();
    }
}
