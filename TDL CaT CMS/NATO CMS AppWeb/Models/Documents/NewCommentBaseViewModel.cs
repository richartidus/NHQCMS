using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Base view model used for creating a new comment sheet.
    /// </summary>
    public abstract class NewCommentBaseViewModel
    {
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
