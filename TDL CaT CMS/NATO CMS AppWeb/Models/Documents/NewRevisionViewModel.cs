using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// View model used for creating a new revision of a document.
    /// </summary>
    public class NewRevisionViewModel
    {
        /// <summary>
        /// ID of the document to create a new revision in.
        /// </summary>
        [Required]
        public int DocumentId { get; set; }
        
        /// <summary>
        /// The number of the document to publish. Used for displaying only.
        /// </summary>
        [DisplayName("Document Number")]
        public string DocumentNumber { get; set; }

        /// <summary>
        /// Classification of the new revision.
        /// </summary>
        [DisplayName("Classification")]
        [Required]
        public int ClassificationId { get; set; }

        /// <summary>
        /// Releasability of the new revision. null = None releasability.
        /// </summary>
        [DisplayName("Releasability")]
        public int? ReleasabilityId { get; set; }

        /// <summary>
        /// SelectList of Classifications.
        /// </summary>
        public SelectList Classifications { get; set; }

        /// <summary>
        /// SelectList of Releasabilities.
        /// </summary>
        public SelectList Releasabilities { get; set; }
    }
}