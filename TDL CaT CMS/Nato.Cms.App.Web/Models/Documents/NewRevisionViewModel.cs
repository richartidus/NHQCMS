using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;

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
        /// Title of the new revision.
        /// </summary>
        [Required]
        [MaxLength(100, ErrorMessage = "The {0} field cannot exceed {1} characters.")]
        [DisplayName("Title")]
        public string Title { get; set; }

        /// <summary>
        /// Classification of the new revision.
        /// </summary>
        [Required]
        public ClassificationEditorModel Classification { get; set; }

        /// <summary>
        /// Gets or sets the releasability information for the new revision.
        /// </summary>
        public ReleasabilityEditorModel Releasability { get; set; }
    }
}
