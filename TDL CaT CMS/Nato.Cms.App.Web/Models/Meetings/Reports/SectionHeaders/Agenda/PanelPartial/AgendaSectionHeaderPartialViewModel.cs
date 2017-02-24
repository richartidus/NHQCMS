using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Agenda.PanelPartial
{
    /// <summary>
    /// View model for the partial to manage <see cref="AgendaSectionHeader"/>s within an <see cref="Agenda"/>.
    /// </summary>
    public class AgendaSectionHeaderPartialViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaSectionHeaderPartialViewModel"/> class.
        /// </summary>
        /// <param name="agenda">
        /// The agenda that the <see cref="AgendaSectionHeader"/>s belong to.
        /// </param>
        public AgendaSectionHeaderPartialViewModel(Domain.Models.Meetings.Reports.Agenda agenda)
        {
            if (agenda == null)
            {
                throw new ArgumentNullException(nameof(agenda));
            }

            AgendaId = agenda.Id;

            if (agenda.AgendaSectionHeaders != null)
            {
                AgendaSectionHeaders = agenda.AgendaSectionHeaders
                    .Select(agendaSectionHeader => new AgendaSectionHeaderPartialItemViewModel(agendaSectionHeader))
                    .OrderBy(agendaSectionHeader => agendaSectionHeader.Position);
            }
        }

        /// <summary>
        /// Gets the database ID of the parent <see cref="Agenda"/>.
        /// </summary>
        public int AgendaId { get; private set; }

        /// <summary>
        /// Gets the list of view models that represent the list of <see cref="AgendaSectionHeaders"/> that belong to
        /// the <see cref="Agenda"/>.
        /// </summary>
        public IEnumerable<AgendaSectionHeaderPartialItemViewModel> AgendaSectionHeaders { get; private set; }
    }
}