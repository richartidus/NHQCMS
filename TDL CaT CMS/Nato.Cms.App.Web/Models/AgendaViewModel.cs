using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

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
        /// <summary>
        /// Gets or sets the ID of the Agenda being managed.
        /// </summary>
        public int AgendaId { get; set; }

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
