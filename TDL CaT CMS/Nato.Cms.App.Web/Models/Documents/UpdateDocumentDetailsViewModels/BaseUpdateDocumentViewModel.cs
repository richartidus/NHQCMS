using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels
{
    /// <summary>
    /// Represents the base view model updating a <see cref="CapabilityTeamDocument"/>.
    /// </summary>
    public abstract class BaseUpdateDocumentViewModel
    {
        /// <summary>
        /// Gets or sets the Id of the <see cref="Document"/> that the view model represents.
        /// </summary>
        public int DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Revision"/> that is currently in draft.
        /// </summary>
        public int RevisionId { get; set; }

        /// <summary>
        /// Gets or sets the title of the <see cref="CapabilityTeamDocument"/> that the view model represents.
        /// </summary>
        [Required]
        [MaxLength(100, ErrorMessage = "The {0} field cannot exceed {1} characters.")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="Revision"/> is the first revision.
        /// </summary>
        public bool IsFirstRevision { get; set; }

        /// <summary>
        /// Gets or sets the selected <see cref="Releasability"/>.
        /// </summary>
        public ReleasabilityEditorModel Releasability { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Classification"/> entities available for selection.
        /// </summary>
        [Required]
        public ClassificationEditorModel Classification { get; set; }
    }
}