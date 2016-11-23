using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Agenda.PanelPartial
{
    /// <summary>
    /// View model for the partial to manage <see cref="AgendaActionItem"/> within a <see cref="Agenda"/>.
    /// </summary>
    public class AgendaActionItemPartialViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaActionItemPartialViewModel"/> class.
        /// </summary>
        /// <param name="agendaAgendaItem">The parent item that the <see cref="AgendaActionItem"/> belong to.</param>
        public AgendaActionItemPartialViewModel(AgendaAgendaItem agendaAgendaItem)
        {
            if (agendaAgendaItem == null)
            {
                throw new ArgumentNullException(nameof(agendaAgendaItem));
            }

            AgendaAgendaItemId = agendaAgendaItem.Id;

            if (agendaAgendaItem.AgendaActionItems != null)
            {
                AgendaActionItems = agendaAgendaItem.AgendaActionItems
                    .Select(agendaActionItem => new AgendaActionItemPartialItemViewModel(agendaActionItem));
            }
        }

        /// <summary>
        /// Gets the database ID of the parent <see cref="AgendaAgendaItem"/>.
        /// </summary>
        public int AgendaAgendaItemId { get; private set; }

        /// <summary>
        /// Gets the list of view models that represent the list of <see cref="AgendaActionItem"/> that belong to the
        /// <see cref="AgendaAgendaItem"/>.
        /// </summary>
        public IEnumerable<AgendaActionItemPartialItemViewModel> AgendaActionItems { get; private set; }
    }
}