using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Models.Domain;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    public class AgreeAgendaViewModel
    {
        /// <summary>
        /// The Id of the meeting that the Agneda belongs to.
        /// </summary>
        [Required]
        public int MeetingId { get; set; }

        /// <summary>
        /// The releasability of the new working paper.
        /// </summary>
        [DisplayName("Releasability")]
        public int? ReleasabilityId { get; set; }

        /// <summary>
        /// Drop down list of Releasabilities.
        /// </summary>
        [Required]        
        public SelectList Releasabilities { get; set; }

        /// <summary>
        /// Originators Choice releasability, used in JS to work out when Originators Choice has been selected.
        /// </summary>
        [Required]
        public Releasability OriginatorsChoiceReleasability { get; set; }

        /// <summary>
        /// Selected communities/nations for Originators Choice (if selected as a releasability).
        /// </summary>
        [DisplayName("Originators Choice")]
        public ReleasabilityMembersViewModelModal OriginatorsChoice { get; set; }
    }
}