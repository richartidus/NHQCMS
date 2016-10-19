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
    /// Writer for <see cref="ReportSectionHeader"/>s.
    /// </summary>
    internal class StandardRecordOfMeetingSectionHeaderWriter : IROMSectionHeaderWriter
    {
        /// <summary>
        /// Generate the <see cref="ReportSectionHeader"/> paragraphs.
        /// </summary>
        /// <param name="reportSectionHeader">The <see cref="ReportSectionHeader"/> to use.</param>
        /// <returns>The <see cref="ReportSectionHeader"/> paragraphs.</returns>
        public List<Paragraph> WriteParagraph(ReportSectionHeader reportSectionHeader)
        {
            var sectionHeadeParagraphs = new List<Paragraph>();

            // Choose the correct styling based on whether the section header is to be carried over.
            var sectionHeaderStyleId = AgendaDocumentStyleInformation.SectionHeaderStyleId;
            if (reportSectionHeader.IsDeleted)
            {
                sectionHeaderStyleId = AgendaDocumentStyleInformation.SectionHeaderStrikedThroughStyleId;
            }

            // Add the section header paragraph.
            sectionHeadeParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportSectionHeader.Name.ToUpper(), sectionHeaderStyleId));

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
                        sectionHeadeParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(paragraph, AgendaDocumentStyleInformation.CommentStyleId));
                    }
                }
            }

            return sectionHeadeParagraphs;
        }
    }
}
