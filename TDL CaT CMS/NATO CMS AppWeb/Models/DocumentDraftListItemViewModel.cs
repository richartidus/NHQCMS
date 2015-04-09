namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for a single draft in the draft documents list.
    /// </summary>
    public class DocumentDraftListItemViewModel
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
        public string DraftDocumentNumber { get; set; }

        /// <summary>
        /// The name of the documents owner.
        /// </summary>
        public string Owner { get; set; }

        /// <summary>
        /// The type of paper the document is.
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// The classification of the document.
        /// </summary>
        public string Classification { get; set; }
    }
}