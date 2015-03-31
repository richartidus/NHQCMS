using Borwell.Library;
using Borwell.Library.Xml.DocumentGeneration;
using BusinessLogicLayer.Reporting.WordDocumentGeneration.AgendaDocumentWriters;
using BusinessLogicLayer.Reporting.WordDocumentGeneration.AgendaDocumentWriters.Interfaces;
using NatoBusinessObjects.BasicObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessLogicLayer.Reporting.WordDocumentGeneration
{
    public static class AgendaDocumentFactory
    {

        public static AgendaWordDocument CreateStandardAgendaDocument(Agenda agenda)
        {

            AgendaDocumentBodyWriterSetUpParameters setUpParameters = new AgendaDocumentBodyWriterSetUpParameters();

            setUpParameters.AgendaItemWriter = new StandardAgendaItemWriter();
            setUpParameters.MeetingActionWriter = new StandardAgendaMeetingActionWriter();
            setUpParameters.ReferenceWriter = new StandardAgendaReferenceWriter(agenda);
            setUpParameters.SectionHeaderWriter = new StandardAgendaSectionHeaderWriter();
            AgendaDocumentBodyWriter documentBodyWriter = new AgendaDocumentBodyWriter(setUpParameters);

            IWordDocumentStyler styler = new StandardAgendaWordDocumentStyler();
            WordprocessingDocumentFacade wordDocument = new WordprocessingDocumentFacade();
            string documentName = DetermineWordFileName(agenda);
            AgendaWordDocument standardDocument = new AgendaWordDocument(agenda, documentName, styler, documentBodyWriter, wordDocument);
            standardDocument.WriteAgendaDocument();

            return standardDocument;
        }

        public static AgendaWordDocument CreateZipArchiveAgendaDocument(Agenda agenda, Dictionary<string, string> zipFileResourceLocations)
        {
            AgendaDocumentBodyWriterSetUpParameters setUpParameters = new AgendaDocumentBodyWriterSetUpParameters();

            WordprocessingDocumentFacade wordDocument = new WordprocessingDocumentFacade();
            setUpParameters.MeetingActionWriter = new HyperlinkedAgendaMeetingActionWriter(agenda, wordDocument);
            setUpParameters.AgendaItemWriter = new StandardAgendaItemWriter();
            setUpParameters.ReferenceWriter = new HyperlinkedAgendaReferenceWriter(agenda, wordDocument, zipFileResourceLocations);
            setUpParameters.SectionHeaderWriter = new StandardAgendaSectionHeaderWriter();
            AgendaDocumentBodyWriter documentBodyWriter = new AgendaDocumentBodyWriter(setUpParameters);

            IWordDocumentStyler styler = new ZipFolderAgendaDocumentStyler();
            string documentName = DetermineWordFileName(agenda);
            AgendaWordDocument standardDocument = new AgendaWordDocument(agenda, documentName, styler, documentBodyWriter, wordDocument);
            standardDocument.WriteAgendaDocument();

            return standardDocument;
        }

        private static string DetermineWordFileName(Agenda agenda)
        {

            string meetingNumber = agenda.Meeting.MeetingNumber;

            return DetermineWordFileName(meetingNumber);
        }

        public static string DetermineWordFileName(string mNumber)
        {
            const string fileName = "{0} TDL CaT Meeting Agenda";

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
