using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Services.DocumentService.Interfaces
{
    /// <summary>
    /// Interface for <see cref="DocumentService"/>.
    /// </summary>
    public interface IDocumentService : IBaseDbEntityService<Document>
    {
        /// <summary>
        /// Method to find and return all of the documents that are checked out to the given user.
        /// </summary>
        /// <param name="user">The user to get all the checked out documents for.</param>
        /// <returns>All the documents that are checked out to the user.</returns>
        IEnumerable<Document> GetCheckedOutDocumentsForUser(User user);
    }
}
