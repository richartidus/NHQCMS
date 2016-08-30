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
        /// Gets the <see cref="DraftSharePointFileStatus"/> of the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision"><see cref="Revision"/> to lookup.</param>
        /// <returns>The <see cref="DraftSharePointFileStatus"/> of the draft <see cref="Revision"/></returns>
        DraftSharePointFileStatus DraftCheckedOutStatus(Revision revision);

        /// <summary>
        /// Gets the <see cref="User"/> that currently has the draft <see cref="Revision"/> checked out.
        /// </summary>
        /// <param name="revision"><see cref="Revision"/> to lookup.</param>
        /// <returns>The <see cref="User"/> that currently has the draft <see cref="Revision"/> checked out.</returns>
        User DraftCheckedOutTo(Revision revision);
    }
}
