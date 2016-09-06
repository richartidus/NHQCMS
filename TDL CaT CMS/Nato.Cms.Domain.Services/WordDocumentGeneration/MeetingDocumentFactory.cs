using System.Collections.Generic;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters;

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
        /// <returns>Agenda Word Document.</returns>
        public static AgendaWordDocument CreateStandardAgendaDocument(
            Agenda agenda,
            string releasability,
            IEnumerable<AgendaActionItem> agendaActionItems,
            bool withLinks = false)
        {
            var documentName = DetermineWordFileName(agenda.Meeting);
            var wordDocument = new WordprocessingDocumentFacade();
            var styler = new StandardAgendaWordDocumentStyler();

            var setUpParameters = new AgendaDocumentBodyWriterSetUpParameters
            {
                SectionHeaderWriter = new StandardAgendaSectionHeaderWriter(),
                AgendaItemWriter = new StandardAgendaItemWriter(),
                ReferenceWriter = new StandardAgendaReferenceWriter(),
                MeetingActionWriter = new StandardAgendaMeetingActionWriter(),
                ActionItemWriter = new StandardAgendaActionItemWriter()
            };

            var documentBodyWriter = new AgendaDocumentBodyWriter(setUpParameters);
            documentBodyWriter.WithLinks = withLinks;

            var standardDocument = new AgendaWordDocument(agenda, releasability, agendaActionItems, documentName, styler, documentBodyWriter, wordDocument);
            standardDocument.WriteAgendaDocument(agenda.Meeting.Group);

            return standardDocument;
        }

        /// <summary>
        /// Create the Record of Meeting Word Document based on a <see cref="Meeting"/>.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> of the Record of Meeting.</param>
        /// <param name="unitOfWork">The <see cref="UnitOfWork"/> to use.</param>
        /// <param name="withLinks">Whether to include links in the document.</param>
        /// <returns>Record of Meeting Word Document.</returns>
        public static RecordOfMeetingWordDocument CreateRecordOfMeetingWordDocument(Meeting meeting, UnitOfWork unitOfWork, bool withLinks = false)
        {
            var documentName = DetermineWordFileName(meeting);
            var wordDocument = new WordprocessingDocumentFacade();
            var styler = new StandardAgendaWordDocumentStyler();

            var setUpParameters = new RecordOfMeetingDocumentBodyWriterSetUpParameters
            {
                RecordOfMeetingSectionHeaderWriter = new StandardRecordOfMeetingSectionHeaderWriter(),
                RecordOfMeetingAgendaItemWriter = new StandardRecordOfMeetingAgendaItemWriter(),
                RecordOfMeetingReferenceWriter = new StandardRecordOfMeetingReferenceWriter(wordDocument, withLinks),
                RecordOfMeetingActionWriter = new StandardRecordOfMeetingActionWriter(),
                RecordActionItemWriter = new StandardRecordActionItemWriter(wordDocument, withLinks)
            };
            var documentBodyWriter = new RecordOfMeetingDocumentBodyWriter(setUpParameters, unitOfWork);

            var standardDocument = new RecordOfMeetingWordDocument(documentName, wordDocument, unitOfWork, styler, documentBodyWriter);
            standardDocument.WriteRecordOfMeetingDocument(meeting);

            return standardDocument;
        }

        /// <summary>
        /// Determines the word document file name from the <see cref="Meeting"/> details.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to use.</param>
        /// <returns>The word documen file name to use.</returns>
        public static string DetermineWordFileName(Meeting meeting)
        {
            return $"{NumberOrdinal.Ordinal(meeting.Number)} {meeting.Group.Name} Meeting Agenda";
        }
    }
}
