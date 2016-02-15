using System.Collections.Generic;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration
{
    public static class AgendaDocumentFactory
    {
        public static AgendaWordDocument CreateStandardAgendaDocument(
            Agenda agenda, 
            string releasability, 
            IEnumerable<MeetingActionItem> meetingActionItem, 
            bool withLinks = false)
        {
            var wordDocument = new WordprocessingDocumentFacade();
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

            IWordDocumentStyler styler = default(IWordDocumentStyler);

            styler = new StandardAgendaWordDocumentStyler();

            var documentName = DetermineWordFileName(agenda.Meeting);
            var standardDocument = new AgendaWordDocument(
                agenda, 
                releasability, 
                meetingActionItem, 
                documentName, 
                styler, 
                documentBodyWriter, 
                wordDocument);
            standardDocument.WriteAgendaDocument(agenda.Meeting.Group);

            return standardDocument;
        }

        /// <summary>
        /// Create the Record of Meeting Word Document based on a <see cref="Meeting"/>
        /// </summary>
        /// <param name="meeting">The Meeting to return the Record of Meeting for</param>
        /// <returns>Record of Meeting Word Document</returns>
        public static RecordOfMeetingWordDocument CreateRecordOfMeetingWordDocument(
            Meeting meeting, 
            UnitOfWork unitOfWork, 
            bool withLinks = false)
        {
            var wordDocument = new WordprocessingDocumentFacade();
            var setUpParameters = new RecordOfMeetingDocumentBodyWriterSetUpParameters
            {
                RecordOfMeetingSectionHeaderWriter = new StandardRecordOfMeetingSectionHeaderWriter(), 
                RecordOfMeetingAgendaItemWriter = new StandardRecordOfMeetingAgendaItemWriter(), 
                RecordOfMeetingReferenceWriter = new StandardRecordOfMeetingReferenceWriter(wordDocument, withLinks), 
                RecordOfMeetingActionWriter = new StandardRecordOfMeetingActionWriter(), 
                RecordOfMeetingMeetingActionItemWriter =
                    new StandardRecordOfMeetingActionItemWriter(wordDocument, withLinks), 
                Meeting = meeting
            };
            var documentBodyWriter = new RecordOfMeetingDocumentBodyWriter(setUpParameters, unitOfWork);

            IWordDocumentStyler styler = new StandardAgendaWordDocumentStyler();
            var documentName = DetermineWordFileName(meeting);

            var standardDocument = new RecordOfMeetingWordDocument(
                unitOfWork, 
                meeting, 
                documentName, 
                styler, 
                documentBodyWriter, 
                wordDocument);
            standardDocument.WriteRecordOfMeetingDocument(meeting.Group);

            return standardDocument;
        }

        private static string DetermineWordFileName(Meeting meeting)
        {
            string meetingNumber = meeting.Number.ToString();

            return DetermineWordFileName(meetingNumber, meeting.Group);
        }

        public static string DetermineWordFileName(string mNumber, Group group)
        {
            var fileName = "{0} " + group.Name + " Meeting Agenda";

            string meetingNumberWithSuperScript;
            int meetingNumber = 0;
            if (int.TryParse(mNumber, out meetingNumber))
            {
                meetingNumberWithSuperScript = NumberOrdinal.Ordinal(meetingNumber);
            }
            else
            {
                meetingNumberWithSuperScript = mNumber;
            }

            return string.Format(fileName, meetingNumberWithSuperScript);
        }
    }
}
