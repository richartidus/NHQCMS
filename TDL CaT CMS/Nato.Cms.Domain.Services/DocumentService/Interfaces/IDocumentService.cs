using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.DocumentService.Interfaces
{
    /// <summary>
    /// Interface for <see cref="DocumentService"/>.
    /// </summary>
    public interface IDocumentService : IBaseDbEntityService<Document>
    {
        /// <summary>
        /// Method to find and return all of the <see cref="Document"/>(s) that are checked out to the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get all the checked out <see cref="Document"/>(s) for.</param>
        /// <returns>All the <see cref="Document"/>(s) that are checked out to the <see cref="User"/>.</returns>
        IEnumerable<Document> GetCheckedOutDocumentsForUser(User user);
    }
}
