using System.Collections.Generic;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration
{
    public static class AgendaDocumentFactory
    {

        public static AgendaWordDocument CreateStandardAgendaDocument(Agenda agenda, string releasability, IEnumerable<MeetingActionItem> meetingActionItem)
        {
            AgendaDocumentBodyWriterSetUpParameters setUpParameters = new AgendaDocumentBodyWriterSetUpParameters
            {
                SectionHeaderWriter = new StandardAgendaSectionHeaderWriter(),
                AgendaItemWriter    = new StandardAgendaItemWriter(),
                ReferenceWriter     = new StandardAgendaReferenceWriter(),
                MeetingActionWriter = new StandardAgendaMeetingActionWriter(),
                ActionItemWriter    = new StandardAgendaActionItemWriter()
            };

            AgendaDocumentBodyWriter documentBodyWriter = new AgendaDocumentBodyWriter(setUpParameters);

            IWordDocumentStyler styler = new StandardAgendaWordDocumentStyler();
            WordprocessingDocumentFacade wordDocument = new WordprocessingDocumentFacade();
            string documentName = DetermineWordFileName(agenda.Meeting);
            AgendaWordDocument standardDocument = new AgendaWordDocument(agenda, releasability, meetingActionItem, documentName, styler, documentBodyWriter, wordDocument);
            standardDocument.WriteAgendaDocument(agenda.Meeting.Group);

            return standardDocument;
        }

        /// <summary>
        /// Create the Record of Meeting Word Document based on a <see cref="Meeting"/>
        /// </summary>
        /// <param name="meeting">The Meeting to return the Record of Meeting for</param>
        /// <returns>Record of Meeting Word Document</returns>
        public static RecordOfMeetingDocumentBodyWriter CreateRecordOfMeetingWordDocument(Meeting meeting, UnitOfWork unitOfWork)
        {
            var setUpParameters = new RecordOfMeetingDocumentBodyWriterSetUpParameters
            {
                RecordOfMeetingSectionHeaderWriter     = new StandardRecordOfMeetingSectionHeaderWriter(),
                RecordOfMeetingAgendaItemWriter        = new StandardRecordOfMeetingAgendaItemWriter(),
                RecordOfMeetingReferenceWriter         = new StandardRecordOfMeetingReferenceWriter(),
                RecordOfMeetingActionWriter            = new StandardRecordOfMeetingActionWriter(),
                RecordOfMeetingMeetingActionItemWriter = new StandardRecordOfMeetingActionItemWriter(),
                Meeting = meeting
            };
            var documentBodyWriter = new RecordOfMeetingDocumentBodyWriter(setUpParameters, unitOfWork);

            IWordDocumentStyler styler = new StandardAgendaWordDocumentStyler();
            WordprocessingDocumentFacade wordDocument = new WordprocessingDocumentFacade();
            string documentName = DetermineWordFileName(meeting);

            var standardDocument = new RecordOfMeetingWord

            return documentBodyWriter;
        }

        private static string DetermineWordFileName(Meeting meeting)
        {
            string meetingNumber = meeting.Number.ToString();

            return DetermineWordFileName(meetingNumber, meeting.Group);
        }

        public static string DetermineWordFileName(string mNumber, Group group)
        {
            var fileName = "{0} "+ group.Name +" Meeting Agenda";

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
