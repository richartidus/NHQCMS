using System.Collections.Generic;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Attendance;
using Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord;
using Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord.Models;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeeting;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration
{
    /// <summary>
    /// Generate meeting documents.
    /// </summary>
    public static class MeetingDocumentFactory
    {
        /// <summary>
        /// Create the Agenda Word Document based on a <see cref="Meeting"/>.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> of the Agenda.</param>
        /// <param name="withHyperlinks">Whether to include hyperlinks in the document.</param>
        /// <returns>Agenda Word Document.</returns>
        public static AgendaWordDocument CreateAgendaWordDocument(Meeting meeting, bool withHyperlinks = false)
        {
            var documentName = $"{NumberOrdinal.Ordinal(meeting.Number)} {meeting.Group.Name} Meeting Agenda";
            var wordDocument = new WordprocessingDocumentFacade();
            var styler = new StandardDocumentStyler();
            var documentBodyWriter = new AgendaDocumentBodyWriter(
                new AgendaDocumentBodyWriterSetUpParameters
                {
                    AgendaSectionHeaderWriter = new AgendaSectionHeaderWriter(),
                    AgendaAgendaItemWriter = new AgendaAgendaItemWriter(),
                    AgendaReferenceWriter = new AgendaReferenceWriter(wordDocument, withHyperlinks),
                    AgendaActionWriter = new AgendaActionWriter(wordDocument, withHyperlinks)
                });

            var standardDocument = new AgendaWordDocument(documentName, wordDocument, styler, documentBodyWriter);
            standardDocument.WriteAgendaDocument(meeting);

            return standardDocument;
        }

        /// <summary>
        /// Create the Record of Meeting Word Document based on a <see cref="Meeting"/>.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> of the Record of Meeting.</param>
        /// <param name="withHyperlinks">Whether to include hyperlinks in the document.</param>
        /// <returns>Record of Meeting Word Document.</returns>
        public static RecordOfMeetingWordDocument CreateRecordOfMeetingWordDocument(Meeting meeting, bool withHyperlinks = false)
        {
            var documentName = $"Record of the {NumberOrdinal.Ordinal(meeting.Number)} {meeting.Group.Name} Meeting";
            var wordDocument = new WordprocessingDocumentFacade();
            var styler = new StandardDocumentStyler();
            var documentBodyWriter = new RecordOfMeetingDocumentBodyWriter(
                new RecordOfMeetingDocumentBodyWriterSetUpParameters
                {
                    RecordOfMeetingSectionHeaderWriter = new RecordOfMeetingSectionHeaderWriter(),
                    RecordOfMeetingAgendaItemWriter = new RecordOfMeetingAgendaItemWriter(),
                    RecordOfMeetingReferenceWriter = new RecordOfMeetingReferenceWriter(wordDocument, withHyperlinks),
                    RecordOfMeetingActionWriter = new RecordOfMeetingActionWriter(wordDocument, withHyperlinks)
                });

            var standardDocument = new RecordOfMeetingWordDocument(documentName, wordDocument, styler, documentBodyWriter);
            standardDocument.WriteRecordOfMeetingDocument(meeting);

            return standardDocument;
        }

        /// <summary>
        /// Create the Action Item Status List Word Document based on a <see cref="Meeting"/>.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> of the Action Item Status List.</param>
        /// <param name="meetingActionItems">Tbe <see cref="BaseActionItem"/>s of the <see cref="Meeting"/>.</param>
        /// <param name="withHyperlinks">Whether to include hyperlinks in the document.</param>
        /// <returns>Action Item Status List Word Document.</returns>
        public static ActionItemWordDocument CreateActionItemStatusListWordDocument(Meeting meeting, IEnumerable<BaseActionItem> meetingActionItems, bool withHyperlinks = false)
        {
            var documentName = $"{NumberOrdinal.Ordinal(meeting.Number)} {meeting.Group.Name} Meeting Action Item Status List";
            var wordDocument = new WordprocessingDocumentFacade();
            var styler = new StandardDocumentStyler();
            var documentBodyWriter = new ActionItemDocumentBodyWriter(withHyperlinks);

            var standardDocument = new ActionItemWordDocument(documentName, wordDocument, styler, documentBodyWriter);
            standardDocument.WriteActionItemStatusListDocument(meeting, meetingActionItems);

            return standardDocument;
        }

        /// <summary>
        /// Create the Movement Record Word Document based on a <see cref="Meeting"/>.
        /// </summary>
        /// <param name="movementRecord">The <see cref="MovementRecord"/> to use.</param>
        /// <param name="withHyperlinks">Whether to include hyperlinks in the document.</param>
        /// <returns>Movement Record Word Document.</returns>
        public static MovementRecordWordDocument CreateMovementRecordWordDocument(MovementRecordModel movementRecord, bool withHyperlinks = false)
        {
            var documentName = movementRecord.DocumentTitle;
            var wordDocument = new WordprocessingDocumentFacade();
            var styler = new StandardDocumentStyler();
            var documentBodyWriter = new MovementRecordDocumentBodyWriter(withHyperlinks);

            var standardDocument = new MovementRecordWordDocument(documentName, wordDocument, styler, documentBodyWriter);
            standardDocument.WriteMovementRecordDocument(movementRecord);

            return standardDocument;
        }

        /// <summary>
        /// Create the Attendance List Word Document based on a <see cref="Meeting"/>.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> of the Attendance List.</param>
        /// <returns>Attendance List Word Document.</returns>
        public static AttendanceWordDocument CreateAttendanceListWordDocument(Meeting meeting)
        {
            var documentName = $"{NumberOrdinal.Ordinal(meeting.Number)} {meeting.Group.Name} Meeting Attendance List";
            var wordDocument = new WordprocessingDocumentFacade();
            var styler = new StandardDocumentStyler();
            var documentBodyWriter = new AttendanceDocumentBodyWriter();

            var standardDocument = new AttendanceWordDocument(documentName, wordDocument, styler, documentBodyWriter);
            standardDocument.WriteAttendanceListDocument(meeting);

            return standardDocument;
        }
    }
}
