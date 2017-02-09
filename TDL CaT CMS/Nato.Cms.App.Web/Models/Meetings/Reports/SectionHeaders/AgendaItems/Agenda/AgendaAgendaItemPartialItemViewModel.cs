using System;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Agenda
{
    /// <summary>
    /// View model for an individual <see cref="AgendaAgendaItem"/> within a panel partial.
    /// </summary>
    public class AgendaAgendaItemPartialItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaAgendaItemPartialItemViewModel"/> class.
        /// </summary>
        /// <param name="agendaAgendaItem">Item the view model will represent.</param>
        public AgendaAgendaItemPartialItemViewModel(AgendaAgendaItem agendaAgendaItem)
        {
            if (agendaAgendaItem == null)
            {
                throw new ArgumentNullException(nameof(agendaAgendaItem));
            }

            Id = agendaAgendaItem.Id;
            Position = agendaAgendaItem.Position;
            Name = agendaAgendaItem.Name;
        }

        /// <summary>
        /// Gets the database ID of the item.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the position for the item with the parent section header.
        /// </summary>
        public int Position { get; private set; }

        /// <summary>
        /// Gets the name of the item.
        /// </summary>
        public string Name { get; private set; }
    }
}
