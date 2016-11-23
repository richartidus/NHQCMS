using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// This view model relates to the <paramref name="AgendaController"/>.
    /// Any views that stem from this Controller can use this view model as a means
    /// to transferring data from the system to the Views DOM.
    /// It is also used by Razor to produce the ValidationMessages.
    /// </summary>
    public class AgendaViewModel
    {
        [Display(Name = "Section")]
        public IList<AgendaSectionHeader> Section_Header_Items { get; set; }

        // Only required for updating an entity.
        public int Section_Header_Id { get; set; }

        [Required(ErrorMessage = "Section name is required")]
        public string Section_Header_Name { get; set; }

        [Required]
        public int Section_Header_Position { get; set; }

        [Required]
        public int Section_Header_Meeting_Id { get; set; }

        public int Section_Header_Meeting_Number { get; set; }

        public int MeetingId { get; set; }

        public int Group_Id { get; set; }

        public string Group_Name { get; set; }

        public bool IsAgendaClosedAndAgreed { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the agenda can be agreed.
        /// </summary>
        public bool CanAgendaBeAgreed { get; set; }

        public int ReportId { get; set; }

        public Meeting Meeting { get; set; }

        public bool Closed { get; set; }
    }
}
