using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.PanelPartial
{
    /// <summary>
    /// View model for an individual <see cref="AgendaActionPartialViewModel"/> within a <see cref="AgendaAction"/>.
    /// </summary>
    public class AgendaActionPartialItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaActionPartialItemViewModel"/> class.
        /// </summary>
        /// <param name="agendaAction">Item the view model will represent.</param>
        public AgendaActionPartialItemViewModel(AgendaAction agendaAction)
        {
            if (agendaAction == null)
            {
                throw new ArgumentNullException(nameof(agendaAction));
            }

            Id = agendaAction.Id;
            Position = agendaAction.Position;
            Description = agendaAction.Description;
        }

        /// <summary>
        /// Gets the database ID of the item.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the position for the action with the parent <see cref="AgendaItem"/>.
        /// </summary>
        public int Position { get; private set; }

        /// <summary>
        /// Gets a description of the action.
        /// </summary>
        public string Description { get; private set; }
    }
}
