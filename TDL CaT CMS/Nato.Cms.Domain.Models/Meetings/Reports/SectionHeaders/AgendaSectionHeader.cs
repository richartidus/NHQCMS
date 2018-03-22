using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders
{
    /// <summary>
    /// A <see cref="AgendaSectionHeader"/> that has been raised within an <see cref="Agenda"/>.
    /// </summary>
    public class AgendaSectionHeader : BaseSectionHeader
    {
        /// <summary>
        /// <see cref="AgendaAgendaItem.Position"/> to use for the first <see cref="AgendaAgendaItem"/> added to
        /// <see cref="AgendaAgendaItems"/>.
        /// </summary>
        public const int StartingAgendaItemPosition = 1;

        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaSectionHeader"/> class.
        /// </summary>
        /// <param name="id">Database ID for the action.</param>
        public AgendaSectionHeader(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaSectionHeader"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected AgendaSectionHeader()
        {
        }

        /// <summary>
        /// Gets the positional context (<see cref="Agenda"/>) the header belongs to.
        /// </summary>
        public override IDataStoreEntity PositionContext => Agenda;

        /// <summary>
        /// Gets or sets the <see cref="Agenda"/> the <see cref="AgendaSectionHeader"/> was raised against.
        /// </summary>
        public virtual Agenda Agenda { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="AgendaAgendaItem"/>s associated to the <see cref="AgendaSectionHeader"/>.
        /// </summary>
        public virtual ICollection<AgendaAgendaItem> AgendaAgendaItems { get; set; }
            = new List<AgendaAgendaItem>();

        /// <summary>
        /// Gets the next <see cref="AgendaAgendaItem.Position"/> for a new item being added to
        /// <see cref="AgendaAgendaItems"/>.
        /// </summary>
        /// <returns>Number to use for a new <see cref="AgendaAgendaItem"/> within this header.</returns>
        public int GetNextAgendaItemPosition()
        {
            var nextAgendaItemPosition = StartingAgendaItemPosition;

            if (AgendaAgendaItems.Any())
            {
                nextAgendaItemPosition = AgendaAgendaItems.Max(agendaItem => agendaItem.Position) + 1;
            }

            return nextAgendaItemPosition;
        }
    }
}
