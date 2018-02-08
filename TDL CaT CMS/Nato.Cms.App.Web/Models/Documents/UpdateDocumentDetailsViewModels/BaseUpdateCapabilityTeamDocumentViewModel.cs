using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels
{
    /// <summary>
    /// Represents the base view model updating a <see cref="CapabilityTeamDocument"/>.
    /// </summary>
    public abstract class BaseUpdateCapabilityTeamDocumentViewModel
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
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="Revision"/> is the first revision.
        /// </summary>
        public bool IsFirstRevision { get; set; }

        /// <summary>
        /// Gets or sets the selected <see cref="Releasability"/>.
        /// </summary>
        [Required]
        public ReleasabilityEditorModel Releasability { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Classification"/> entities available for selection.
        /// </summary>
        public SelectList Classifications { get; set; }

        /// <summary>
        /// Gets or sets the Id of the selected.
        /// </summary>
        [Required]
        [DisplayName("Classification")]
        public int ClassificationId { get; set; }
    }
}