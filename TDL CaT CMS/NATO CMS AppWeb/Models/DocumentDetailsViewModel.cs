using System.Collections.Generic;
using System.ComponentModel;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model of the main details of a document.
    /// </summary>
    public class DocumentDetailsViewModel
    {
        /// <summary>
        /// The database ID of the document.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The number of the document.
        /// </summary>
        [DisplayName("Number")]
        public string DocumentNumber { get; set; }

        /// <summary>
        /// The title of the document.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// The documents classification.
        /// </summary>
        public string Classification { get; set; }

        /// <summary>
        /// The releasability of the document.
        /// </summary>
        public string Releasability { get; set; }

        /// <summary>
        /// List of revisions that the document has.
        /// </summary>
        public IEnumerable<DocumentDetailsRevisionViewModel> Revisions { get; set; }

        /// <summary>
        /// The details of a draft document (or null if the document contains no draft copy).
        /// </summary>
        public DocumentDetailsDraftViewModel Draft { get; set; }
    }
}