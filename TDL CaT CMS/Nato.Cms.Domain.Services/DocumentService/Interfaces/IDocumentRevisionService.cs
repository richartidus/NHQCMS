using System.Collections.Generic;
using System.IO;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using File = Nato.Cms.Domain.Models.File;

namespace Nato.Cms.Domain.Services.DocumentService.Interfaces
{
    /// <summary>
    /// Interface for a document revision service.
    /// </summary>
    public interface IDocumentRevisionService
    {
        /// <summary>
        /// Deletes the draft <see cref="Revision"/> (and <see cref="Document"/> if only drafts exist).
        /// </summary>
        /// <param name="revision">The draft <see cref="Revision"/> that is to be deleted.</param>
        /// <param name="userPerofrmingAction">The <see cref="User"/> performing the action.</param>
        /// <exception cref="ModelInvalidException">Exception thrown if the <see cref="Revision"/> is not in a valid state.</exception>
        void DraftDelete(Revision revision, User userPerofrmingAction);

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
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        /// <param name="comment">The <see cref="User"/>'s check in comment.</param>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS properties.</param>
        void DraftCheckIn(Revision revision, Stream fileStream, FileType fileType, User userPerformingAction, string comment, bool prioritizeCms = false);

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
        /// Force discards the check out of the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to force discard check out.</param>
        void DraftCheckOutForceDiscard(Revision revision);

        /// <summary>
        /// Gets whether the draft <see cref="Revision"/> is checked out.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <returns>Whether the draft <see cref="Revision"/> is checked out.</returns>
        bool DraftCheckedOut(Revision revision);

        /// <summary>
        /// Gets the <see cref="User"/> that currently has the draft <see cref="Revision"/> checked out.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <returns>The <see cref="User"/> that currently has the draft <see cref="Revision"/> checked out.</returns>
        User DraftCheckedOutTo(Revision revision);

        /// <summary>
        /// Gets the draft <see cref="Revision"/> file stream.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        /// <returns>The draft <see cref="Revision"/> file stream.</returns>
        Stream DraftFileStream(Revision revision, User userPerformingAction);

        /// <summary>
        /// Publishes a draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to publish.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        void DraftPublish(Revision revision, User userPerformingAction);

        /// <summary>
        /// Publishes a draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to publish.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        /// <param name="fileStream">Stream to publish to SharePoint.</param>
        /// <param name="syncMetadata">Whether to sync metadata within the file before publishing.</param>
        void DraftPublish(Revision revision, User userPerformingAction, Stream fileStream, bool syncMetadata = true);

        /// <summary>
        /// Resync the metadata associated with a document with the data within the database.
        /// </summary>
        /// <param name="revision">Revision to resync.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        void DraftResyncMetadata(Revision revision, User userPerformingAction);

        /// <summary>
        /// Updates the name of a <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to update the file name for. </param>
        /// <param name="userPerfomingAction">The user performing the action.</param>
        void UpdateRevisionFileName(Revision revision, User userPerfomingAction);

        /// <summary>
        /// Gets the published <see cref="Revision"/> file stream.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <param name="revisionFile">The revision <see cref="File"/> to lookup.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        /// <param name="skipPermissionCheck">Whether the additional permission checks can be skipped.</param>
        /// <param name="skipReleasabilityCheck">Whether the additional releaseability checks can be skipped.</param>
        /// <returns>The published <see cref="Revision"/> file stream.</returns>
        Stream PublishedFileStream(Revision revision, File revisionFile, User userPerformingAction, bool skipPermissionCheck = false, bool skipReleasabilityCheck = false);

        /// <summary>
        /// Method for getting all the <see cref="Revision"/>(s) that are checked out to the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get all the checked out <see cref="Revision"/>(s) for.</param>
        /// <returns>All the <see cref="Revision"/>(s) that are checked out to the <see cref="User"/>.</returns>
        IEnumerable<Revision> GetAllCheckedOutToUser(User user);

        /// <summary>
        /// Moves a draft revision from one meeting to another.
        /// </summary>
        /// <param name="draftRevision">Revision to move.</param>
        /// <param name="targetMeeting">Meeting to move draft revision to.</param>
        /// <param name="userPerformingAction">User performing the move.</param>
        void MoveDraftRevisionToMeeting(Revision draftRevision, Meeting targetMeeting, User userPerformingAction);
    }
}
