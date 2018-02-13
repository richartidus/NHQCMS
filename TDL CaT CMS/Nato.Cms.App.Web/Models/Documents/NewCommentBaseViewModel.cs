using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;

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
        /// Gets or sets the releasability information for the new revision.
        /// </summary>
        public ReleasabilityEditorModel Releasability { get; set; }

        /// <summary>
        /// Whether a template should be created for the new document.
        /// </summary>
        [Required]
        [DisplayName("Template")]
        public bool CreateTemplate { get; set; }
    }
}
