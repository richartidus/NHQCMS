using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.CloseMeeting
{
    /// <summary>
    /// View model to preview changes to a document number.
    /// </summary>
    public class DocumentNumberChangeViewModel
    {
        /// <summary>
        /// Gets or sets the ID of the <see cref="Document"/> whos number will change.
        /// </summary>
        public int DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the current document number.
        /// </summary>
        public string CurrentDocumentNumber { get; set; }

        /// <summary>
        /// Gets or sets the document number that will be used instead.
        /// </summary>
        public string NewDocumentNumber { get; set; }

        /// <summary>
        /// Gets or sets the type of <see cref="Document"/>.
        /// </summary>
        public string DocumentType { get; set; }
    }
}