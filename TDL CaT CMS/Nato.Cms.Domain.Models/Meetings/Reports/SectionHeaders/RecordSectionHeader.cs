using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders
{
    /// <summary>
    /// A <see cref="RecordSectionHeader"/> that has been raised within an <see cref="Reports.Record"/>.
    /// </summary>
    public class RecordSectionHeader : BaseSectionHeader
    {
        /// <summary>
        /// <see cref="RecordAgendaItem.Position"/> to use for the first <see cref="RecordAgendaItem"/> added to
        /// <see cref="RecordAgendaItems"/>.
        /// </summary>
        public const int StartingAgendaItemPosition = 1;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordSectionHeader"/> class.
        /// </summary>
        /// <param name="id">Database ID for the action.</param>
        public RecordSectionHeader(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordSectionHeader"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected RecordSectionHeader()
        {
        }

        /// <summary>
        /// Gets the positional context (<see cref="Record"/>) the header belongs to.
        /// </summary>
        public override IDataStoreEntity PositionContext => Record;

        /// <summary>
        /// Gets or sets the <see cref="AgendaItemElementState"/> of the reference.
        /// </summary>
        public AgendaItemElementState State { get; set; }
            = AgendaItemElementState.Open;

        /// <summary>
        /// Gets or sets the <see cref="Record"/> the <see cref="RecordSectionHeader"/> was raised against.
        /// </summary>
        public virtual Record Record { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="RecordAgendaItem"/>s associated to the <see cref="RecordSectionHeader"/>.
        /// </summary>
        public virtual ICollection<RecordAgendaItem> RecordAgendaItems { get; set; }
            = new List<RecordAgendaItem>();

        /// <summary>
        /// Gets a value indicating whether all <see cref="RecordAgendaItem"/>s have been discussed.
        /// </summary>
        public bool AllDiscussed => RecordAgendaItems.All(recordAgendaItem => recordAgendaItem.AllDiscussed);

        /// <summary>
        /// Gets the next <see cref="RecordAgendaItem.Position"/> for a new item being added to
        /// <see cref="RecordAgendaItems"/>.
        /// </summary>
        /// <returns>Number to use for a new <see cref="RecordAgendaItem"/> within this header.</returns>
        public int GetNextAgendaItemPosition()
        {
            var nextAgendaItemPosition = StartingAgendaItemPosition;

            if (RecordAgendaItems.Any())
            {
                nextAgendaItemPosition = RecordAgendaItems.Max(agendaItem => agendaItem.Position) + 1;
            }

            return nextAgendaItemPosition;
        }
    }
}
