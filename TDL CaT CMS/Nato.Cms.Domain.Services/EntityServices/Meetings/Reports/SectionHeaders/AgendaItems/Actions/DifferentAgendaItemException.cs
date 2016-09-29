using System;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Exception thrown when two <see cref="BaseAction"/> entities were expected to have the same parent agenda item.
    /// </summary>
    public class DifferentAgendaItemException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DifferentAgendaItemException"/> class.
        /// </summary>
        /// <param name="actionA">First <see cref="BaseAction"/> with mismatching parent.</param>
        /// <param name="actionB">Second <see cref="BaseAction"/> with mismatching parent.</param>
        public DifferentAgendaItemException(BaseAction actionA, BaseAction actionB)
            : base($"{nameof(BaseAction)} entities are assigned to different parent agenda items.")
        {
            ActionA = actionA;
            ActionB = actionB;
        }

        /// <summary>
        /// Gets the <see cref="BaseAction"/> which is assigned to a different agenda item than <see cref="ActionB"/>.
        /// </summary>
        public BaseAction ActionA { get; private set; }

        /// <summary>
        /// Gets the <see cref="BaseAction"/> which is assigned to a different agenda item than <see cref="ActionA"/>.
        /// </summary>
        public BaseAction ActionB { get; private set; }
    }
}
