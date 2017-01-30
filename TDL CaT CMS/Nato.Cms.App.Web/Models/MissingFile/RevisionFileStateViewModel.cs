using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.FileStates;

namespace Nato.Cms.App.Web.Models.MissingFile
{
    /// <summary>
    /// View model for <see cref="RevisionFileState"/>.
    /// </summary>
    public class RevisionFileStateViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RevisionFileStateViewModel"/> class.
        /// </summary>
        /// <param name="revisionFileState">Details model to create view model from.</param>
        public RevisionFileStateViewModel(RevisionFileState revisionFileState)
        {
            RevisionId = revisionFileState.Revision.Id;
            RevisionStatus = revisionFileState.Revision.Status;
            RevisionDocumentNumber = revisionFileState.Revision.DocumentNumberForRevision;
            DocumentId = revisionFileState.Revision.Document.Id;

            HasDraftDatabase = revisionFileState.HasDraftDatabase;
            HasDraftFile = revisionFileState.HasDraftSharePointFile;

            HasPublishedDatabase = revisionFileState.HasPublishedDatabase;
            HasPublishedFile = revisionFileState.HasPublishedSharePointFile;

            if (string.IsNullOrEmpty(RevisionDocumentNumber))
            {
                RevisionDocumentNumber = "N/A";
            }
        }

        /// <summary>
        /// Gets the ID of the <see cref="Revision"/> this model is for.
        /// </summary>
        public int RevisionId { get; }

        /// <summary>
        /// Gets the revision status.
        /// </summary>
        public RevisionStatus RevisionStatus { get; }

        /// <summary>
        /// Gets the document number for the revision.
        /// </summary>
        public string RevisionDocumentNumber { get; }

        /// <summary>
        /// Gets the ID of the <see cref="Document"/> the revision belongs to.
        /// </summary>
        public int DocumentId { get; }

        /// <summary>
        /// Gets a value indicating whether the revision has a draft entry in the database.
        /// </summary>
        public bool HasDraftDatabase { get; }

        /// <summary>
        /// Gets a value indicating whether the revision has a draft entry in SharePoint.
        /// </summary>
        public bool HasDraftFile { get; }

        /// <summary>
        /// Gets a value indicating whether the revision has a published entry in the database.
        /// </summary>
        public bool HasPublishedDatabase { get; }

        /// <summary>
        /// Gets a value indicating whether the revision has a published entry in SharePoint.
        /// </summary>
        public bool HasPublishedFile { get; }
    }
}
