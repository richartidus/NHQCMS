using System.Collections.Generic;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models.Interfaces
{
    /// <summary>
    ///  Interface for a document.
    /// </summary>
    public interface IDocument : IDataStoreEntity
    {
        /// <summary>
        /// Gets the source of the document.
        /// </summary>
        DocumentOwner Originator { get; }

        /// <summary>
        /// Gets the group of the document.
        /// </summary>
        Group Group { get; }

        /// <summary>
        /// Gets or sets the title of the document.
        /// </summary>
        string Title { get; set; }

        /// <summary>
        /// Gets the <see cref="Document"/> number the latest <see cref="Revision"/>.
        /// </summary>
        string DocumentNumber { get; }

        /// <summary>
        /// Gets the <see cref="Document"/> name the latest <see cref="Revision"/>.
        /// </summary>
        string DocumentName { get; }

        /// <summary>
        /// Gets the base part of the document number.
        /// </summary>
        string DocumentNumberBase { get; }

        /// <summary>
        /// Gets the revisions for this document
        /// </summary>
        ICollection<Revision> Revisions { get; }

        /// <summary>
        /// Gets the current classification for the document
        /// </summary>
        Classification Classification { get; }

        /// <summary>
        /// Gets the current Releasability of the document
        /// </summary>
        Releasability Releasability { get; }

        /// <summary>
        /// Gets the <see cref="DocumentType"/> as a <see cref="PaperType"/>.
        /// </summary>
        PaperType PaperType { get; }

        /// <summary>
        /// Gets the type of document
        /// </summary>
        DocumentType Type { get; }

        /// <summary>
        /// Gets the permission required to view metadata of the document.
        /// </summary>
        Permission ViewPublishedMetadataPermission { get; }

        /// <summary>
        /// Gets the permission required to create a new revision.
        /// </summary>
        Permission NewRevisionPermission { get; }

        /// <summary>
        /// Gets the permission required to check out/in a draft revision.
        /// </summary>
        Permission CheckOutInDraftPermission { get; }

        /// <summary>
        /// Gets the permission required to view draft documents.
        /// </summary>
        Permission ViewDraftPermission { get; }

        /// <summary>
        /// Gets the permission required to view published revisions.
        /// </summary>
        Permission ViewPublishedRevisionPermission { get; }

        /// <summary>
        /// Gets the permission required to request that a draft be published.
        /// </summary>
        Permission RequestPublishPermission { get; }

        /// <summary>
        /// Gets the permission required to publish or reject a draft revision.
        /// </summary>
        Permission PublishRejectPermission { get; }

        /// <summary>
        /// Gets the draft revision.
        /// </summary>
        Revision Draft { get; }

        /// <summary>
        /// Gets a value indicating whether the document contains a revision in the draft status.
        /// </summary>
        bool HasDraft { get; }

        /// <summary>
        /// Gets the current revision number of the document.
        /// </summary>
        /// <remarks>Revision number could be for a draft.</remarks>
        int RevisionNumber { get; }

        /// <summary>
        /// Gets a value indicating whether the document only contains drafts (no published revisions).
        /// </summary>
        bool OnlyContainsDrafts { get; }

        /// <summary>
        /// Gets the SharePoint Content Type for this type of document.
        /// </summary>
        string SharePointContentTypeId { get; }

        /// <summary>
        /// Returns the revisions of this document that are publicly available.
        /// </summary>
        /// <returns>The revisions of this document that are publicly available.</returns>
        IEnumerable<Revision> GetPublishedRevisions();

        /// <summary>
        /// Returns the <see cref="Document"/> number of a given <see cref="Revision"/>.
        /// </summary>
        /// <param name="revisionNumber"><see cref="Revision"/> number to use.</param>
        /// <returns><see cref="Document"/> number of a given <see cref="Revision"/>.</returns>
        string RevisionDocumentNumber(int revisionNumber);

        /// <summary>
        /// Returns the <see cref="Document"/> name of a given <see cref="Revision"/>.
        /// </summary>
        /// <param name="revisionNumber"><see cref="Revision"/> number to use.</param>
        /// <returns><see cref="Document"/> name of a given <see cref="Revision"/>.</returns>
        string RevisionDocumentName(int revisionNumber);

        /// <summary>
        /// Checks whether a <see cref="User"/> can start a collaboration on the document.
        /// </summary>
        /// <param name="user">User to determine whether can start a collaboration on the document.</param>
        /// <returns>Boolean value as to whether the user can start a collaboration on the document.</returns>
        bool CanStartCollaborationOnDocument(User user);

        /// <summary>
        /// Returns version of document.
        /// </summary>
        /// <param name="revisionNumber">The number of the revision to return the version for.</param>
        /// <returns>Version of the document, depending on the revision number provided.</returns>
        Revision GetRevision(int revisionNumber);

        /// <summary>
        /// Used to find the latest published version of a Document for displaying in the Reference view.
        /// </summary>
        /// <returns>The latest published revision of a document.</returns>
        Revision GetLatestPublishedRevision();

        /// <summary>
        /// Return the latest created revision, either draft or published.
        /// </summary>
        /// <returns>The latest created revision, either draft or published.</returns>
        Revision GetLatestCreatedRevision();

        /// <summary>
        /// Returns the unpublished revision for a document.
        /// </summary>
        /// <returns>The unpublished revision.</returns>
        /// <remarks>Returns null if no draft available.</remarks>
        Revision GetUnpublishedRevision();

        /// <summary>
        /// Checks if a user can work with draft documents.
        /// </summary>
        /// <param name="user">The user to check if they can work with drafts of this document.</param>
        /// <returns>True if the user can work with drafts of the document, false otherwise.</returns>
        bool UserCanWorkWithDrafts(User user);
    }
}
