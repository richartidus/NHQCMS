using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// This is the business object "Meeting Report".
    /// </summary>
    public class Report : DataStoreEntityBase
    {
        /// <summary>
        /// <see cref="BaseActionItem.Number"/> to use for the first <see cref="RecordActionItem"/> added to
        /// <see cref="RecordActionItems"/>.
        /// </summary>
        private const int StartingRecordActionItemNumber = 1;

        protected Report()
        {
        }

        /// <summary>
        /// Used for creating a Report object.
        /// </summary>
        /// <param name="Id"></param>
        public Report(int Id = default(int))
            : base(Id)
        {
        }

        /// <summary>
        /// The FK relating to a Meeting.
        /// </summary>
        [ForeignKey("Meeting")]
        public int MeetingId { get; set; }

        /// <summary>
        /// A Meeting has one Report, a Report belongs to one Meeting.
        /// </summary>
        public virtual Meeting Meeting { get; set; }

        /// <summary>
        /// A meeting can have many Section Headers. This is also needed for the
        /// <see cref="GetSectionHeaderBasedOnMeeting"/> method.
        /// </summary>
        public virtual ICollection<ReportSectionHeader> ReportSectionHeaders { get; set; }

        /// <summary>
        /// Gets the next <see cref="BaseActionItem.Number"/> for a new item being added to
        /// <see cref="RecordActionItem"/>.
        /// </summary>
        /// <param name="meetingRaisingAt">The <see cref="Models.Meeting"/> the item is being raised at.</param>
        /// <returns>Number to use for a new <see cref="RecordActionItem"/>.</returns>
        public int GetNextRecordActionItemNumber(Meeting meetingRaisingAt)
        {
            var nextActionItemNumber = StartingRecordActionItemNumber;

            var allRecordActionItems = ReportSectionHeaders
                .SelectMany(reportSectionHeader => reportSectionHeader.ReportAgendaItems
                    .SelectMany(reportAgendaItem => reportAgendaItem.RecordActionItems));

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
