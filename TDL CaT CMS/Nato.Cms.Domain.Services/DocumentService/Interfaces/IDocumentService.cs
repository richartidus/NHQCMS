using Nato.Cms.Domain.Models;

/**
 * DraftCheckIn()
 * +DraftCheckOut()
 * +DraftCheckOutDiscard()
 * +DraftCheckOutForceDiscard()
 * +DraftCheckedOut()
 * +DraftCheckedOutTo()
 *
 * DraftPublish()
 *
 * DraftFile()
 * PublishedFile()
 * OriginalPublishedFile()
 */
namespace Nato.Cms.Domain.Services.DocumentService.Interfaces
{
    /// <summary>
    /// Interface for a document service.
    /// </summary>
    public interface IDocumentService
    {
        /// <summary>
        /// Checks out the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to check out.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        void DraftCheckOut(Revision revision, User userPerformingAction);

        /// <summary>
        /// Discards the check out of the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to discard check out.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        void DraftCheckOutDiscard(Revision revision, User userPerformingAction);

        /// <summary>
        /// Force discards the check out of the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to force discard check out.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        void DraftCheckOutForceDiscard(Revision revision, User userPerformingAction);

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
