using System.Collections.Generic;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// A <see cref="BaseAction"/> that has been raised within an <see cref="Agenda"/>.
    /// </summary>
    public class AgendaAction : BaseAction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaAction"/> class.
        /// </summary>
        /// <param name="id">Database ID for the action.</param>
        public AgendaAction(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaAction"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected AgendaAction()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="AgendaAgendaItem"/> the action was raised against.
        /// </summary>
        public virtual AgendaAgendaItem AgendaAgendaItem { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="AgendaActionItem"/> the action was raised against.
        /// </summary>
        public virtual AgendaActionItem AgendaActionItem { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="AgendaActionItem"/>s associated to the action.
        /// </summary>
        public virtual ICollection<AgendaActionItem> AgendaActionItems { get; set; }
            = new List<AgendaActionItem>();

        /// <summary>
        /// Gets the positional context (<see cref="AgendaAgendaItem"/>) the action belongs to.
        /// </summary>
        public override IDataStoreEntity PositionContext => AgendaAgendaItem;

        /// <summary>
        /// Gets the <see cref="Meeting"/> the action was raised at.
        /// </summary>
        public override Meeting Meeting => AgendaAgendaItem.AgendaSectionHeader.Agenda.Meeting;
    }
}
