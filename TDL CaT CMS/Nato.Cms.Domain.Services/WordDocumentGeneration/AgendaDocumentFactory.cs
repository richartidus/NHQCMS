using System.Collections.Generic;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration
{
    public static class AgendaDocumentFactory
    {

        public static AgendaWordDocument CreateStandardAgendaDocument(Agenda agenda, string releasability, IEnumerable<MeetingActionItem> meetingActionItem)
        {

            AgendaDocumentBodyWriterSetUpParameters setUpParameters = new AgendaDocumentBodyWriterSetUpParameters();

            setUpParameters.AgendaItemWriter = new StandardAgendaItemWriter();
            setUpParameters.MeetingActionWriter = new StandardAgendaMeetingActionWriter();
            setUpParameters.ActionItemWriter = new StandardAgendaActionItemWriter();
            setUpParameters.ReferenceWriter = new StandardAgendaReferenceWriter(agenda);
            setUpParameters.SectionHeaderWriter = new StandardAgendaSectionHeaderWriter();
            AgendaDocumentBodyWriter documentBodyWriter = new AgendaDocumentBodyWriter(setUpParameters);

            IWordDocumentStyler styler = new StandardAgendaWordDocumentStyler();
            WordprocessingDocumentFacade wordDocument = new WordprocessingDocumentFacade();
            string documentName = DetermineWordFileName(agenda);
            AgendaWordDocument standardDocument = new AgendaWordDocument(agenda, releasability, meetingActionItem, documentName, styler, documentBodyWriter, wordDocument);
            standardDocument.WriteAgendaDocument(agenda.Meeting.Group);

            return standardDocument;
        }

        private static string DetermineWordFileName(Agenda agenda)
        {
            string meetingNumber = agenda.Meeting.Number.ToString();

            return DetermineWordFileName(meetingNumber, agenda.Meeting.Group);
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
