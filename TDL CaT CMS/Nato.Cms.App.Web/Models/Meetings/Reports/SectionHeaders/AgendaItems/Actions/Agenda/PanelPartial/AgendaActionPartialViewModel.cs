using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.PanelPartial
{
    /// <summary>
    /// View model for the partial to manage <see cref="AgendaAction"/>s within a <see cref="Agenda"/>.
    /// </summary>
    public class AgendaActionPartialViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaActionPartialViewModel"/> class.
        /// </summary>
        /// <param name="agendaAgendaItem">The parent item that the <see cref="AgendaAction"/>s belong to.</param>
        public AgendaActionPartialViewModel(AgendaAgendaItem agendaAgendaItem)
        {
            if (agendaAgendaItem == null)
            {
                throw new ArgumentNullException(nameof(agendaAgendaItem));
            }

            AgendaAgendaItemId = agendaAgendaItem.Id;

            if (agendaAgendaItem.AgendaActions != null)
            {
                AgendaActions = agendaAgendaItem.AgendaActions
                    .Select(agendaAction => new BaseActionPartialItemViewModel(agendaAction, agendaAction.AgendaActionItem != null))
                    .OrderBy(agendaAction => agendaAction.Position);
            }
        }

        /// <summary>
        /// Gets the database ID of the parent <see cref="AgendaAgendaItem"/>.
        /// </summary>
        public int AgendaAgendaItemId { get; private set; }

        /// <summary>
        /// Gets the list of view models that represent the list of <see cref="AgendaAction"/> that belong to the
        /// <see cref="AgendaAgendaItem"/>.
        /// </summary>
        public IEnumerable<BaseActionPartialItemViewModel> AgendaActions { get; private set; }
    }
}