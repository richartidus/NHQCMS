using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.DocumentService.Interfaces
{
    /// <summary>
    /// Interface for a document service.
    /// </summary>
    public interface IDocumentService
    {
        /// <summary>
        /// Gets whether the draft <see cref="Revision"/> is checked out.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <returns>Whether the draft <see cref="Revision"/> is checked out</returns>
        bool DraftCheckedOut(Revision revision);

        /// <summary>
        /// Gets the <see cref="User"/> that currently has the draft <see cref="Revision"/> checked out.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <returns>The <see cref="User"/> that currently has the draft <see cref="Revision"/> checked out.</returns>
        User DraftCheckedOutTo(Revision revision);
    }
}
