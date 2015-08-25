using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// View model used for creating a new comment sheet for a document.
    /// </summary>
    public class NewCommentViewModel
    {
        /// <summary>
        /// ID of the document to create a new comment sheet for.
        /// </summary>
        [Required]
        public int DocumentId { get; set; }
        
        /// <summary>
        /// The number of the document the comment sheet will be for. Used for display only.
        /// </summary>
        [DisplayName("Document Number")]
        public string DocumentNumber { get; set; }

        /// <summary>
        /// Classification of the new comment sheet.
        /// </summary>
        [DisplayName("Classification")]
        [Required]
        public int ClassificationId { get; set; }

        /// <summary>
        /// Releasability of the new comment sheet. null = None releasability.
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
