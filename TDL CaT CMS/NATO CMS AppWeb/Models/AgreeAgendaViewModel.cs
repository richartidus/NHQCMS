using System.ComponentModel.DataAnnotations;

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
