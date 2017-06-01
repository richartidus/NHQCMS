using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base;
using Nato.Cms.Common;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Agenda
{
    /// <summary>
    /// View model for previewing an <see cref="Agenda"/>.
    /// </summary>
    public class AgendaPreviewViewModel : IReportPreviewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaPreviewViewModel"/> class.
        /// </summary>
        /// <param name="agenda"><see cref="Agenda"/> to represent.</param>
        public AgendaPreviewViewModel(Domain.Models.Meetings.Reports.Agenda agenda)
        {
            MeetingId = agenda.Meeting.Id;
            GroupName = agenda.Meeting.Group.Name;
            HeadingLines = GetHeadingLines(agenda.Meeting);
            SectionHeaders = agenda.AgendaSectionHeaders.Select(sectionHeader => new AgendaSectionHeaderPreviewViewModel(sectionHeader));
        }

        /// <summary>
        /// Gets the ID of the <see cref="Meeting"/> the agenda is for.
        /// </summary>
        public int MeetingId { get; }

        /// <summary>
        /// Gets the name of the <see cref="Group"/> the agenda is for.
        /// </summary>
        public string GroupName { get; }

        /// <summary>
        /// Gets the strings to use as the heading of the agenda.
        /// </summary>
        public IEnumerable<string> HeadingLines { get; }

        /// <summary>
        /// Gets headers associated with the agenda.
        /// </summary>
        public IEnumerable<ISectionHeaderPreviewModel> SectionHeaders { get; }

        /// <summary>
        /// Gets the formatted heading for a agenda.
        /// </summary>
        /// <param name="meeting"><see cref="Meeting"/> the agenda is for.</param>
        /// <returns>Enumerable of strings to use as headings in agenda previews.</returns>
        private static IEnumerable<string> GetHeadingLines(Meeting meeting)
        {
            var headingLines = new List<string>();

            headingLines.AddRange(GetGroupHeadingLines(meeting.Group));
            headingLines.AddRange(GetMeetingHeadingLines(meeting));

            return headingLines;
        }

        /// <summary>
        /// Gets the group components of a agenda heading.
        /// </summary>
        /// <param name="group"><see cref="Group"/> the agenda is for.</param>
        /// <returns>Group lines of a agenda heading.</returns>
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
        /// Gets the meeting components of a agenda heading.
        /// </summary>
        /// <param name="meeting"><see cref="Meeting"/> the agenda is for.</param>
        /// <returns>Meeting lines of a agenda heading.</returns>
        private static IEnumerable<string> GetMeetingHeadingLines(Meeting meeting)
        {
            return new[]
            {
                $"{NumberOrdinal.Ordinal(meeting.Number)} {meeting.Group.Name} Meeting Agenda"
            };
        }
    }
}