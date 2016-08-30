using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.Domain.Services.DocumentService.Interfaces
{
    /// <summary>
    /// Interface for a document service.
    /// </summary>
    public interface IDocumentService
    {
        /// <summary>
        /// Gets the <see cref="User"/> that currently has the draft <see cref="Revision"/> checked out.
        /// </summary>
        /// <param name="revision"><see cref="Revision"/> to lookup.</param>
        /// <returns><see cref="User"/> that currently has the draft <see cref="Revision"/> checked out.</returns>
        User DraftCheckedOutTo(Revision revision);

        /// <summary>
        /// Retrieve the check out status for a revision.
        /// </summary>
        /// <param name="revision">The revision to retrieve the check out status for.</param>
        /// <returns>Check status for</returns>
        DraftSharePointFileStatus GetDraftCheckOutStatus(Revision revision);
    }
}
