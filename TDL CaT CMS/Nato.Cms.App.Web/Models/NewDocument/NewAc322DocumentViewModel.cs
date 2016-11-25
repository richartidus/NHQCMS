using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// View model to be used when generating a new AC322 document
    /// </summary>
    public class NewAc322DocumentViewModel : NewAc322DocumentBaseViewModel
    {
        /// <summary>
        /// Id of the Community that owns this document
        /// </summary>
        [Required]
        [DisplayName("Caveat")]
        public int? CommunityId { get; set; }

        /// <summary>
        /// List of communities
        /// </summary>
        public SelectList Communities { get; set; }

        /// <summary>
        /// Gets or sets the ID of the Panel the document is being created for.
        /// </summary>
        /// <remarks>
        /// Used during header generation. Drop-down populated using <see cref="TargetSubstructures"/>.
        /// </remarks>
        [Required]
        [DisplayName("Panel")]
        public int? PanelId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the Capability Team the document is being created for.
        /// </summary>
        /// <remarks>Optional. Used during header generation. Drop-down populated via client-side AJAX.</remarks>
        [DisplayName("Capability Team")]
        public int? CapabilityTeamId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the Subordinate Group the document is being created for.
        /// </summary>
        /// <remarks>Optional. Used during header generation. Drop-down populated via client-side AJAX.</remarks>
        [DisplayName("Subordinate Group")]
        public int? SubordinateGroupId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the document will involve invited <see cref="Nation"/>s.
        /// </summary>
        /// <remarks>If true " (INV)" is appended to the document number.</remarks>
        [Required]
        public bool? Invited { get; set; }

        /// <summary>
        /// Substructure element (e.g. C3 Board or Capability Panel) the document is being submitted to
        /// </summary>
        public SelectList TargetSubstructures { get; set; }
    }
}
