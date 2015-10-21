using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for a single unpublished document.
    /// </summary>
    public class UnpublishedDocumentListItemViewModel
    {
        /// <summary>
        /// Database ID of the document containing a draft.
        /// </summary>
        public int DocumentId { get; set; }

        /// <summary>
        /// The title of the document.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// The document number of the draft revision.
        /// </summary>
        public string DocumentNumber { get; set; }

        /// <summary>
        /// The name of the documents owner.
        /// </summary>
        public string Owner { get; set; }

        /// <summary>
        /// The type of paper the document is.
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Status of the revision
        /// </summary>
        public RevisionStatus Status { get; set; }
    
        /// <summary>
        /// The classification of the document.
        /// </summary>
        public string Classification { get; set; }
    }
}