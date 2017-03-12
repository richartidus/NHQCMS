using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base;
using Nato.Cms.Common;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Record
{
    /// <summary>
    /// View model for previewing a <see cref="Record"/>.
    /// </summary>
    public class RecordPreviewViewModel : IReportPreviewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordPreviewViewModel"/> class.
        /// </summary>
        /// <param name="record"><see cref="Record"/> to represent.</param>
        public RecordPreviewViewModel(Domain.Models.Meetings.Reports.Record record)
        {
            MeetingId = record.Meeting.Id;
            GroupName = record.Meeting.Group.Name;
            HeadingLines = GetHeadingLines(record.Meeting);
            SectionHeaders = record.RecordSectionHeaders.Select(sectionHeader => new RecordSectionHeaderPreviewViewModel(sectionHeader));
        }

        /// <summary>
        /// Gets the ID of the <see cref="Meeting"/> the record is for.
        /// </summary>
        public int MeetingId { get; }

        /// <summary>
        /// Gets the name of the <see cref="Group"/> the record is for.
        /// </summary>
        public string GroupName { get; }

        /// <summary>
        /// Gets the strings to use as the heading of the record.
        /// </summary>
        public IEnumerable<string> HeadingLines { get; }

        /// <summary>
        /// Gets headers associated with the record.
        /// </summary>
        public IEnumerable<ISectionHeaderPreviewModel> SectionHeaders { get; }

        /// <summary>
        /// Gets the formatted heading for a record.
        /// </summary>
        /// <param name="meeting"><see cref="Meeting"/> the record is for.</param>
        /// <returns>Enumerable of strings to use as headings in record previews.</returns>
        private static IEnumerable<string> GetHeadingLines(Meeting meeting)
        {
            var headingLines = new List<string>();

            headingLines.AddRange(GetGroupHeadingLines(meeting.Group));
            headingLines.AddRange(GetMeetingHeadingLines(meeting));

            return headingLines;
        }

        /// <summary>
        /// Gets the group components of a record heading.
        /// </summary>
        /// <param name="group"><see cref="Group"/> the record is for.</param>
        /// <returns>Group lines of a record heading.</returns>
        private static IEnumerable<string> GetGroupHeadingLines(Group group)
        {
            var headingLines = new List<string>();

            if (group.Parent != null)
            {
                headingLines = GetGroupHeadingLines(group.Parent).ToList();
            }

            headingLines.Add(group.GetGroupDocumentName());
            return headingLines;
        }

        /// <summary>
        /// Gets the meeting components of a record heading.
        /// </summary>
        /// <param name="meeting"><see cref="Meeting"/> the record is for.</param>
        /// <returns>Meeting lines of a record heading.</returns>
        private static IEnumerable<string> GetMeetingHeadingLines(Meeting meeting)
        {
            return new[]
            {
                $"Record of the {NumberOrdinal.Ordinal(meeting.Number)} {meeting.Group.Name} Meeting",
                $"Held at {meeting.Location}",
                $"{DateTimeExtensions.FormattedDateRange(meeting.Start, meeting.End)}"
            };
        }
    }
}