using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Agenda.PanelPartial
{
    /// <summary>
    /// View model for the partial to manage <see cref="AgendaAgendaItem"/>s within an
    /// <see cref="AgendaSectionHeader"/>.
    /// </summary>
    public class AgendaAgendaItemPartialViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaAgendaItemPartialViewModel"/> class.
        /// </summary>
        /// <param name="agendaSectionHeader">
        /// The parent item that the <see cref="AgendaAgendaItem"/>s belong to.
        /// </param>
        public AgendaAgendaItemPartialViewModel(AgendaSectionHeader agendaSectionHeader)
        {
            if (agendaSectionHeader == null)
            {
                throw new ArgumentNullException(nameof(agendaSectionHeader));
            }

            AgendaSectionHeaderId = agendaSectionHeader.Id;
            AgendaSectionHeaderPosition = agendaSectionHeader.Position;

            if (agendaSectionHeader.AgendaAgendaItems != null)
            {
                AgendaAgendaItems = agendaSectionHeader.AgendaAgendaItems
                    .Select(agendaAgendaItem => new AgendaAgendaItemPartialItemViewModel(agendaAgendaItem))
                    .OrderBy(agendaAgendaItem => agendaAgendaItem.Position);
            }
        }

        /// <summary>
        /// Gets the database ID of the parent <see cref="AgendaSectionHeader"/>.
        /// </summary>
        public int AgendaSectionHeaderId { get; private set; }

        /// <summary>
        /// Gets the agenda item's section position of the parent <see cref="AgendaSectionHeader"/>.
        /// </summary>
        public int AgendaSectionHeaderPosition { get; private set; }

        /// <summary>
        /// Gets the list of view models that represent the list of <see cref="AgendaAgendaItems"/> that belong to the
        /// <see cref="AgendaSectionHeader"/>.
        /// </summary>
        public IEnumerable<AgendaAgendaItemPartialItemViewModel> AgendaAgendaItems { get; private set; }
    }
}
