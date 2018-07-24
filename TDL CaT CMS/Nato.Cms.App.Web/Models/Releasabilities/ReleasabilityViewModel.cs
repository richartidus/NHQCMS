using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityMembersEditor;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Releasabilities
{
    /// <summary>
    /// View model for the <see cref="Releasability"/> model.
    /// </summary>
    public class ReleasabilityViewModel
    {
        /// <summary>
        /// Gets or sets the ID of the <see cref="Releasability"/>.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="Releasability"/>.
        /// </summary>
        [Required]
        [MaxLength(Releasability.NameMaxLength, ErrorMessage = "{0} cannot exceed {1} characters.")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the members that belong to the <see cref="Releasability"/>.
        /// </summary>
        public ReleasabilityMembersViewModel Members { get; set; }
            = new ReleasabilityMembersViewModel();

        /// <summary>
        /// Gets a value indicating whether the <see cref="Releasability"/> can be modified.
        /// </summary>
        public bool CanModify
        {
            get
            {
                return Name != Releasability.NoneReleasabilityName;
            }
        }
    }
}
