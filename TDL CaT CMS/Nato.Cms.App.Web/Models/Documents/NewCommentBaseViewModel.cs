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
        /// SelectList of Classifications.
        /// </summary>
        public SelectList Classifications { get; set; }

        /// <summary>
        /// Contains releasability information for the new revision
        /// </summary>
        public EditorForReleasabilityViewModel Releasability { get; set; }

        /// <summary>
        /// Whether a template should be created for the new document.
        /// </summary>
        [Required]
        [DisplayName("Template")]
        public bool CreateTemplate { get; set; }
    }
}
