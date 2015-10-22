using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters
{
    class StandardRecordOfMeetingAgendaItemWriter : IROMAgendaItemWriter
    {
        public List<Paragraph> WriteParagraph(ReportAgendaItem reprotAgendaItem)
        {
            List<Paragraph> agendaItemParagraphs = new List<Paragraph>();
            Paragraph agendaItemParagraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(reprotAgendaItem.Name, AgendaDocumentStyleInformation.AgendaItemStyleId);
            agendaItemParagraphs.Add(agendaItemParagraph);
            if (!string.IsNullOrEmpty(reprotAgendaItem.FreeText))
            {
                Paragraph freeText = WordprocessingMLHelper.QuickParagraphCreateWithStyle(reprotAgendaItem.FreeText, AgendaDocumentStyleInformation.AgendaItemStyleId);
                agendaItemParagraphs.Add(freeText);
            }
            return agendaItemParagraphs;
        }
    }
}
