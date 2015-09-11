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

    }
}