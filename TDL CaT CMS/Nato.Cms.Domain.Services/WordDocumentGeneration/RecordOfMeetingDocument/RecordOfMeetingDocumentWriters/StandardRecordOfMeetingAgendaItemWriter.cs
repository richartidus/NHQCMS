using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters
{
    internal class StandardRecordOfMeetingAgendaItemWriter : IROMAgendaItemWriter
    {
        public List<Paragraph> WriteParagraph(ReportAgendaItem reportAgendaItem)
        {
            List<Paragraph> agendaItemParagraphs = new List<Paragraph>();
            Paragraph agendaItemParagraph = default(Paragraph);

            if (reportAgendaItem.IsDeleted)
                agendaItemParagraph =
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportAgendaItem.Name.ToUpper(),
                        AgendaDocumentStyleInformation.AgendaStrikeThroughItemStyleId);
            else
                agendaItemParagraph =
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportAgendaItem.Name.ToUpper(),
                        AgendaDocumentStyleInformation.AgendaItemStyleId);

            agendaItemParagraphs.Add(agendaItemParagraph);
            if (!string.IsNullOrEmpty(reportAgendaItem.FreeText))
            {
                agendaItemParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                    reportAgendaItem.FreeText, AgendaDocumentStyleInformation.FreeTextId));
            }
            return agendaItemParagraphs;
        }
    }
}
