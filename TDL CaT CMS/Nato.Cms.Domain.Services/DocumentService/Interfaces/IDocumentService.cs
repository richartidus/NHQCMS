using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.DocumentService.Interfaces
{
    /// <summary>
    /// Interface for a document service.
    /// </summary>
    public interface IDocumentService
    {
        /// <summary>
        /// Return the user that currently has the revision checked out.
        /// </summary>
        /// <param name="revision">Revision to determine the user that has it checked out.</param>
        /// <returns>User that currently has the revision checked out.</returns>
        User GetCheckedOutToUser(Revision revision);
    }
}
