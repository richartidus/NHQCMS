using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Agenda.PanelPartial
{
    /// <summary>
    /// View model for the partial to manage <see cref="AgendaReference"/>s within a <see cref="Agenda"/>.
    /// </summary>
    public class AgendaReferencePartialViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaReferencePartialViewModel"/> class.
        /// </summary>
        /// <param name="agendaAgendaItem">The parent item that the <see cref="AgendaReference"/>s belong to.</param>
        public AgendaReferencePartialViewModel(AgendaAgendaItem agendaAgendaItem)
        {
            if (agendaAgendaItem == null)
            {
                throw new ArgumentNullException(nameof(agendaAgendaItem));
            }

            AgendaAgendaItemId = agendaAgendaItem.Id;

            if (agendaAgendaItem.AgendaReferences != null)
            {
                AgendaReferences = agendaAgendaItem.AgendaReferences
                    .Select(agendaReference => new BaseReferencePartialItemViewModel(agendaReference))
                    .OrderBy(agendaReference => agendaReference.Position);
            }
        }

        /// <summary>
        /// Gets the database ID of the parent <see cref="AgendaAgendaItem"/>.
        /// </summary>
        public int AgendaAgendaItemId { get; private set; }

        /// <summary>
        /// Gets the list of view models that represent the list of <see cref="AgendaReferences"/> that belong to the
        /// <see cref="AgendaAgendaItem"/>.
        /// </summary>
        public IEnumerable<BaseReferencePartialItemViewModel> AgendaReferences { get; private set; }
    }
}