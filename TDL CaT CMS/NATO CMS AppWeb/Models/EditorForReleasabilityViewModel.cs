using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model containing releasability information for an object
    /// </summary>
    public class EditorForReleasabilityViewModel
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public EditorForReleasabilityViewModel()
        {
            OriginatorsChoice = new ReleasabilityMembersViewModelModal();
        }

        /// <summary>
        /// The releasability of the new working paper.
        /// </summary>
        [Required]
        [DisplayName("Releasability")]
        public int? ReleasabilityId { get; set; }

        /// <summary>
        /// Drop down list of Releasabilities.
        /// </summary>
        public SelectList Releasabilities { get; set; }

        /// <summary>
        /// Originators Choice releasability, used in JS to work out when Originators Choice has been selected.
        /// </summary>
        public Releasability OriginatorsChoiceReleasability { get; set; }

        /// <summary>
        /// Selected communities/nations for Originators Choice (if selected as a releasability).
        /// </summary>
        [DisplayName("Originators Choice")]
        public ReleasabilityMembersViewModelModal OriginatorsChoice { get; set; }
    }
}
