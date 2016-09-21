using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Exception thrown when two <see cref="AgendaAction"/> entities were expected to have the same parent
    /// <see cref="AgendaItem"/>.
    /// </summary>
    public class DifferentAgendaItemException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DifferentAgendaItemException"/> class.
        /// </summary>
        /// <param name="actionA">First <see cref="AgendaAction"/> with mismatching parent.</param>
        /// <param name="actionB">Second <see cref="AgendaAction"/> with mismatching parent.</param>
        public DifferentAgendaItemException(AgendaAction actionA, AgendaAction actionB)
            : base($"{nameof(AgendaAction)} entities have different {nameof(AgendaAction.AgendaItem)} values.")
        {
            ActionA = actionA;
            ActionB = actionB;
        }

        /// <summary>
        /// Gets the <see cref="AgendaAction"/> which is assigned to a different <see cref="AgendaItem"/> then
        /// <see cref="ActionB"/>.
        /// </summary>
        public AgendaAction ActionA { get; private set; }

        /// <summary>
        /// Gets the <see cref="AgendaAction"/> which is assigned to a different <see cref="AgendaItem"/> then
        /// <see cref="ActionA"/>.
        /// </summary>
        public AgendaAction ActionB { get; private set; }
    }
}
