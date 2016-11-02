using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeeting
{
    /// <summary>
    /// Writer for <see cref="RecordSectionHeader"/>s.
    /// </summary>
    internal class RecordOfMeetingSectionHeaderWriter : IDocumentContentWriter<RecordSectionHeader>
    {
        /// <summary>
        /// Generate the <see cref="RecordSectionHeader"/> paragraphs.
        /// </summary>
        /// <param name="reportSectionHeader">The <see cref="RecordSectionHeader"/> to use.</param>
        /// <returns>The <see cref="RecordSectionHeader"/> paragraphs.</returns>
        public List<Paragraph> WriteParagraph(RecordSectionHeader reportSectionHeader)
        {
            var sectionHeadeParagraphs = new List<Paragraph>();

            // Add the section header paragraph.
            sectionHeadeParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportSectionHeader.Name.ToUpper(), StandardDocumentStyleInformation.SectionHeaderStyleId));

            // Are there any comments for the section header?
            if (string.IsNullOrEmpty(reportSectionHeader.FreeText) == false)
            {
                // Add the default comment title.
                sectionHeadeParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreate($"The {reportSectionHeader.Report.Meeting.Group.Name}:"));

                // Split each comment paragraph, as these are numbered individually.
                var freeTextParagraphs = reportSectionHeader.FreeText.Split(new[] { "\n" }, StringSplitOptions.None);
                foreach (var paragraph in freeTextParagraphs)
                {
                    // Add each comment paragaph, if its not empty.
                    if (string.IsNullOrWhiteSpace(paragraph) == false)
                    {
                        sectionHeadeParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(paragraph, StandardDocumentStyleInformation.CommentStyleId));
                    }
                }
            }

            return sectionHeadeParagraphs;
        }
    }
}
