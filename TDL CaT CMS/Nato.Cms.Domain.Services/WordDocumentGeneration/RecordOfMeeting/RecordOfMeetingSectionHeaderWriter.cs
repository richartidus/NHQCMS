using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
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
        /// <param name="recordSectionHeader">The <see cref="RecordSectionHeader"/> to use.</param>
        /// <returns>The <see cref="RecordSectionHeader"/> paragraphs.</returns>
        public List<Paragraph> WriteParagraph(RecordSectionHeader recordSectionHeader)
        {
            var sectionHeadeParagraphs = new List<Paragraph>();

            // Add the section header paragraph.
            sectionHeadeParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(recordSectionHeader.Name.ToUpper(), StandardDocumentStyleInformation.SectionHeaderStyleId));

            // Are there any comments for the section header?
            if (recordSectionHeader.Comments.Any())
            {
                // Add the default comment title.
                sectionHeadeParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreate($"The {recordSectionHeader.Record.Meeting.Group.Name}:"));

                // Add each comment paragraph.
                foreach (var sectionHeaderComment in recordSectionHeader.Comments)
                {
                    sectionHeadeParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(sectionHeaderComment.Comment, StandardDocumentStyleInformation.CommentStyleId));
                }
            }

            return sectionHeadeParagraphs;
        }
    }
}
