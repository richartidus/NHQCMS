using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters
{
    internal class StandardRecordOfMeetingSectionHeaderWriter : IROMSectionHeaderWriter
    {
        public List<Paragraph> WriteParagraph(ReportSectionHeader reportSectionHeader)
        {
            List<Paragraph> agendaItemParagraphs = new List<Paragraph>();
            Paragraph agendaItemParagraph = default(Paragraph);

            if (reportSectionHeader.IsDeleted)
            {
                agendaItemParagraph =
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                        reportSectionHeader.Name.ToUpper(), 
                        AgendaDocumentStyleInformation.SectionStrikeThroughHeaderStyleId);
            }
            else
            {
                agendaItemParagraph =
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                        reportSectionHeader.Name.ToUpper(), 
                        AgendaDocumentStyleInformation.SectionHeaderStyleId);
            }

            agendaItemParagraphs.Add(agendaItemParagraph);
            if (!string.IsNullOrEmpty(reportSectionHeader.FreeText))
            {
                var freeTextParagraphs = reportSectionHeader.FreeText.Split(
                    new[] { "\n" }, 
                    StringSplitOptions.None);

                agendaItemParagraphs.Add(
                    WordprocessingMLHelper.QuickParagraphCreate(
                        string.Format("The {0}:", reportSectionHeader.Report.Meeting.Group.Name)));

                foreach (var paragraph in freeTextParagraphs)
                {
                    if (!string.IsNullOrWhiteSpace(paragraph))
                    {
                        agendaItemParagraphs.Add(
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(paragraph, "ListParagraph"));
                    }
                }
            }

            return agendaItemParagraphs;
        }
    }
}
