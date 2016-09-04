using System.IO;
using Nato.Cms.Domain.Models;
using CmsFile = Nato.Cms.Domain.Models.File;
using CmsUser = Nato.Cms.Domain.Models.User;

namespace Nato.Cms.Domain.Services.DocumentService.Interfaces
{
    /// <summary>
    /// Interface for a document service.
    /// </summary>
    public interface IDocumentService
    {
        /// <summary>
        /// Gets whether a draft <see cref="Revision"/> exists.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <returns>Whether a draft <see cref="Revision"/> exists.</returns>
        bool DraftExists(Revision revision);

        /// <summary>
        /// Checks in the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to check in.</param>
        /// <param name="fileStream">The file <see cref="Stream"/> to store.</param>
        /// <param name="fileType">The <see cref="FileType"/> to store.</param>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        /// <param name="comment">The <see cref="CmsUser"/>'s check in comment.</param>
        void DraftCheckIn(Revision revision, Stream fileStream, FileType fileType, CmsUser userPerformingAction, string comment);

        /// <summary>
        /// Checks out the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to check out.</param>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        void DraftCheckOut(Revision revision, CmsUser userPerformingAction);

        /// <summary>
        /// Discards the check out of the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to discard check out.</param>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        void DraftCheckOutDiscard(Revision revision, CmsUser userPerformingAction);

        /// <summary>
        /// Force discards the check out of the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to force discard check out.</param>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        void DraftCheckOutForceDiscard(Revision revision, CmsUser userPerformingAction);

        /// <summary>
        /// Gets whether the draft <see cref="Revision"/> is checked out.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <returns>Whether the draft <see cref="Revision"/> is checked out</returns>
        bool DraftCheckedOut(Revision revision);

        /// <summary>
        /// Gets the <see cref="CmsUser"/> that currently has the draft <see cref="Revision"/> checked out.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <returns>The <see cref="CmsUser"/> that currently has the draft <see cref="Revision"/> checked out.</returns>
        CmsUser DraftCheckedOutTo(Revision revision);

        /// <summary>
        /// Gets the draft <see cref="Revision"/> file stream.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        /// <returns>The draft <see cref="Revision"/> file stream.</returns>
        Stream DraftFileStream(Revision revision, CmsUser userPerformingAction);

        /// <summary>
        /// Publishes a draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to publish.</param>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        void DraftPublish(Revision revision, CmsUser userPerformingAction);

        /// <summary>
        /// Gets the published <see cref="Revision"/> file stream.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <param name="revisionFile">The revision <see cref="CmsFile"/> to lookup.</param>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        /// <returns>The published <see cref="Revision"/> file stream.</returns>
        Stream PublishedFileStream(Revision revision, CmsFile revisionFile, CmsUser userPerformingAction);
    }
}
