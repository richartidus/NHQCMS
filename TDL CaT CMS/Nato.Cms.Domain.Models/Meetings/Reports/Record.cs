using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Meetings.Reports
{
    /// <summary>
    /// Represents a <see cref="Meeting"/> record.
    /// </summary>
    public class Record : DataStoreEntityBase
    {
        /// <summary>
        /// <see cref="RecordSectionHeader.Position"/> to use for the first <see cref="RecordSectionHeader"/> added to
        /// <see cref="RecordSectionHeaders"/>.
        /// </summary>
        public const int StartingSectionHeaderPosition = 1;

        /// <summary>
        /// <see cref="BaseActionItem.Number"/> to use for the first <see cref="RecordActionItem"/> added to
        /// <see cref="Record"/>.
        /// </summary>
        private const int StartingRecordActionItemNumber = 1;

        /// <summary>
        /// Initializes a new instance of the <see cref="Record"/> class.
        /// </summary>
        /// <param name="id">Database ID for the action.</param>
        public Record(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Record"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected Record()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="Meeting"/> for this <see cref="Record"/>.
        /// </summary>
        public virtual Meeting Meeting { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="RecordSectionHeader"/>s associated to the <see cref="Record"/>.
        /// </summary>
        public virtual ICollection<RecordSectionHeader> RecordSectionHeaders { get; set; }
            = new List<RecordSectionHeader>();

        /// <summary>
        /// Gets the next <see cref="RecordSectionHeader.Position"/> for a new header being added to
        /// <see cref="RecordSectionHeaders"/>.
        /// </summary>
        /// <returns>Number to use for a new <see cref="RecordSectionHeader"/> within this record.</returns>
        public int GetNextSectionHeaderPosition()
        {
            var nextSectionHeaderPosition = StartingSectionHeaderPosition;

            if (RecordSectionHeaders.Any())
            {
                nextSectionHeaderPosition = RecordSectionHeaders.Max(sectionHeader => sectionHeader.Position) + 1;
            }

            return nextSectionHeaderPosition;
        }

        /// <summary>
        /// Gets the next <see cref="BaseActionItem.Number"/> for a new item being added to
        /// <see cref="RecordActionItem"/>.
        /// </summary>
        /// <param name="meetingRaisingAt">The <see cref="Models.Meeting"/> the item is being raised at.</param>
        /// <returns>Number to use for a new <see cref="RecordActionItem"/>.</returns>
        public int GetNextRecordActionItemNumber(Meeting meetingRaisingAt)
        {
            var nextActionItemNumber = StartingRecordActionItemNumber;

            var allRecordActionItems = RecordSectionHeaders
                .SelectMany(recordSectionHeader => recordSectionHeader.RecordAgendaItems
                    .SelectMany(recordAgendaItem => recordAgendaItem.RecordActionItems));

            var itemsRaisedAtSameMeeting = allRecordActionItems
                .Where(recordActionItem => recordActionItem.GetMeetingRaisedAt().Id == meetingRaisingAt.Id)
                .ToList();

            if (itemsRaisedAtSameMeeting.Any())
            {
                nextActionItemNumber = itemsRaisedAtSameMeeting.Max(recordActionItem => recordActionItem.Number) + 1;
            }

            return nextActionItemNumber;
        }
    }
}
