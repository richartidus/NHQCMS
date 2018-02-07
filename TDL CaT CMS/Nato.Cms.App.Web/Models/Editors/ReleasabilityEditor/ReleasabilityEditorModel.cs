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
        /// Gets or sets the selected <see cref="Releasability"/>.
        /// </summary>
        [Required]
        [DisplayName("Releasability")]
        public int? ReleasabilityId { get; set; }

        /// <summary>
        /// Gets or sets the selected communities / nations for Originators Choice (if selected as a releasability).
        /// </summary>
        [DisplayName("Originators Choice")]
        public ReleasabilityMembersViewModel OriginatorsChoiceMembers { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Releasability"/> entities for selection.
        /// </summary>
        public SelectList Releasabilities { get; set; }
    }
}
