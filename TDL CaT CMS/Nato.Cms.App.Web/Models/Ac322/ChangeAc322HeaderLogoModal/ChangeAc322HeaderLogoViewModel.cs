using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Ac322.ChangeAc322HeaderLogoModal
{
    /// <summary>
    /// View model for updating the <see cref="ImsHeaderLogo"/> use on an <see cref="Ac322Document"/>.
    /// </summary>
    [Bind(Exclude = nameof(HeaderLogos))]
    public class ChangeAc322HeaderLogoViewModel
    {
        /// <summary>
        /// Gets or sets the ID of the <see cref="Ac322Document"/> to change.
        /// </summary>
        [Required]
        public int Ac322DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="ImsHeaderLogo"/> to use on the <see cref="Ac322Document"/>.
        /// </summary>
        [Required]
        [DisplayName("New Header Logo")]
        public int NewHeaderLogoId { get; set; }

        /// <summary>
        /// Gets or sets the list of <see cref="ImsHeaderLogo"/>s that can be used on an <see cref="Ac322Document"/>.
        /// </summary>
        public SelectList HeaderLogos { get; set; }
    }
}