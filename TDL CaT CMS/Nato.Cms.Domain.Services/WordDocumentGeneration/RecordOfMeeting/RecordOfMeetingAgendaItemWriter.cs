using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeeting
{
    /// <summary>
    /// Writer for <see cref="RecordAgendaItem"/>s.
    /// </summary>
    internal class RecordOfMeetingAgendaItemWriter : IDocumentContentWriter<RecordAgendaItem>
    {
        /// <summary>
        /// Generate the <see cref="RecordAgendaItem"/> paragraphs.
        /// </summary>
        /// <param name="recordAgendaItem">The <see cref="RecordAgendaItem"/> to use.</param>
        /// <returns>The <see cref="RecordAgendaItem"/> paragraphs.</returns>
        public List<Paragraph> WriteParagraph(RecordAgendaItem recordAgendaItem)
        {
            var agendaItemParagraphs = new List<Paragraph>();

            // Add the agenda item paragraph.
            agendaItemParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(recordAgendaItem.Name, StandardDocumentStyleInformation.AgendaItemStyleId));

            // Are there any comments for the agenda item?
            if (string.IsNullOrEmpty(recordAgendaItem.FreeText) == false)
            {
                // Add the default comment title.
                agendaItemParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreate($"The {recordAgendaItem.RecordSectionHeader.Record.Meeting.Group.Name}:"));

                // Split each comment paragraph, as these are numbered individually.
                var freeTextParagraphs = recordAgendaItem.FreeText.Split(new[] { "\n" }, StringSplitOptions.None);
                foreach (var paragraph in freeTextParagraphs)
                {
                    // Add each comment paragaph, if its not empty.
                    if (string.IsNullOrWhiteSpace(paragraph) == false)
                    {
                        agendaItemParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(paragraph, StandardDocumentStyleInformation.CommentStyleId));
                    }
                }
            }

            return agendaItemParagraphs;
        }
    }
}
