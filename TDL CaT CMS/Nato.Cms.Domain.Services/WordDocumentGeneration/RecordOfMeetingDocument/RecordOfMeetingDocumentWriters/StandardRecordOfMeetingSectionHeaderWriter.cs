using System.Collections.Generic;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters
{
    class StandardRecordOfMeetingSectionHeaderWriter : IROMSectionHeaderWriter
    {
        public List<Paragraph> WriteParagraph(ReportSectionHeader reportSectionHeader)
        {
            List<Paragraph> agendaItemParagraphs = new List<Paragraph>();
            Paragraph agendaItemParagraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportSectionHeader.Name, AgendaDocumentStyleInformation.AgendaItemStyleId);
            agendaItemParagraphs.Add(agendaItemParagraph);
            if (!string.IsNullOrEmpty(reportSectionHeader.FreeText))
            {
                Paragraph freetext = WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportSectionHeader.FreeText, AgendaDocumentStyleInformation.AgendaItemStyleId);
                agendaItemParagraphs.Add(freetext);
            }
            return agendaItemParagraphs;
        }
    }
}
