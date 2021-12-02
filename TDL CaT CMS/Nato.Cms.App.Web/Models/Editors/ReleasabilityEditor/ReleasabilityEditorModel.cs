using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityMembersEditor;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor
{
    /// <summary>
    /// Model for the <see cref="Releasability"/> model.
    /// </summary>
    [Bind(Include = "ReleasabilityId,OriginatorsChoiceMembers")]
    public class ReleasabilityEditorModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityEditorModel"/> class.
        /// </summary>
        public ReleasabilityEditorModel()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityEditorModel"/> class.
        /// </summary>
        /// <param name="id">The Id to set.</param>
        public ReleasabilityEditorModel(int id)
        {
            ReleasabilityId = id;
        }

        /// <summary>
        /// Gets or sets the selected <see cref="Releasability"/>.
        /// </summary>
        [Required]
        [DisplayName("Releasability")]
        public int? ReleasabilityId { get; set; }

        /// <summary>
        /// Gets or sets the selected communities / nations for Originators Choice (if selected as a releasability).
        /// </summary>
        public ReleasabilityMembersViewModel OriginatorsChoiceMembers { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Releasability"/> entities for selection.
        /// </summary>
        public SelectList Releasabilities { get; set; }
    }
}
