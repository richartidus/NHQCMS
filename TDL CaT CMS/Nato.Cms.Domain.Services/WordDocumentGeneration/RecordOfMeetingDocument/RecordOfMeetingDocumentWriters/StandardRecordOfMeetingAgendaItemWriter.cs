using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters
{
    /// <summary>
    /// Writer for <see cref="ReportAgendaItem"/>s.
    /// </summary>
    internal class StandardRecordOfMeetingAgendaItemWriter : IROMAgendaItemWriter
    {
        /// <summary>
        /// Generate the <see cref="ReportAgendaItem"/> paragraphs.
        /// </summary>
        /// <param name="reportAgendaItem">The <see cref="ReportAgendaItem"/> to use.</param>
        /// <returns>The <see cref="ReportAgendaItem"/> paragraphs.</returns>
        public List<Paragraph> WriteParagraph(ReportAgendaItem reportAgendaItem)
        {
            var agendaItemParagraphs = new List<Paragraph>();

            // Choose the correct styling based on whether the agenda item is to be carried over.
            var agendaItemStyleId = AgendaDocumentStyleInformation.AgendaItemStyleId;
            if (reportAgendaItem.IsDeleted)
            {
                agendaItemStyleId = AgendaDocumentStyleInformation.AgendaItemStrikedThroughStyleId;
            }

            // Add the agenda item paragraph.
            agendaItemParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportAgendaItem.Name, agendaItemStyleId));

            // Are there any comments for the agenda item?
            if (string.IsNullOrEmpty(reportAgendaItem.FreeText) == false)
            {
                // Add the default comment title.
                agendaItemParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreate($"The {reportAgendaItem.Report_Section_Header.Report.Meeting.Group.Name}:"));

                // Split each comment paragraph, as these are numbered individually.
                var freeTextParagraphs = reportAgendaItem.FreeText.Split(new[] { "\n" }, StringSplitOptions.None);
                foreach (var paragraph in freeTextParagraphs)
                {
                    // Add each comment paragaph, if its not empty.
                    if (string.IsNullOrWhiteSpace(paragraph) == false)
                    {
                        agendaItemParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(paragraph, AgendaDocumentStyleInformation.CommentStyleId));
                    }
                }
            }

            return agendaItemParagraphs;
        }
    }
}
