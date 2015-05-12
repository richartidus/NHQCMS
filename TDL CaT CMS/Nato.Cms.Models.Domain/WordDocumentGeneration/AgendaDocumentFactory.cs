using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWreiters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters;
using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration
{
    public static class AgendaDocumentFactory
    {

        public static AgendaWordDocument CreateStandardAgendaDocument(Agenda agenda, IEnumerable<MeetingActionItem> meetingActionItem)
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
            AgendaWordDocument standardDocument = new AgendaWordDocument(agenda, meetingActionItem, documentName, styler, documentBodyWriter, wordDocument);
            standardDocument.WriteAgendaDocument(agenda.Meeting.Group);

            return standardDocument;
        }

        public static AgendaWordDocument CreateZipArchiveAgendaDocument(Agenda agenda, Dictionary<string, string> zipFileResourceLocations)
        {
            //AgendaDocumentBodyWriterSetUpParameters setUpParameters = new AgendaDocumentBodyWriterSetUpParameters();

            //WordprocessingDocumentFacade wordDocument = new WordprocessingDocumentFacade();
            //setUpParameters.MeetingActionWriter = new HyperlinkedAgendaMeetingActionWriter(agenda, wordDocument);
            //setUpParameters.AgendaItemWriter = new StandardAgendaItemWriter();
            //setUpParameters.ReferenceWriter = new HyperlinkedAgendaReferenceWriter(agenda, wordDocument, zipFileResourceLocations);
            //setUpParameters.SectionHeaderWriter = new StandardAgendaSectionHeaderWriter();
            //AgendaDocumentBodyWriter documentBodyWriter = new AgendaDocumentBodyWriter(setUpParameters);

            //IWordDocumentStyler styler = new ZipFolderAgendaDocumentStyler();
            //string documentName = DetermineWordFileName(agenda);
            //AgendaWordDocument standardDocument = new AgendaWordDocument(agenda, documentName, styler, documentBodyWriter, wordDocument);
            //standardDocument.WriteAgendaDocument();

            //return standardDocument;

            throw new NotImplementedException();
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
