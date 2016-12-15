using System.Collections.Generic;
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

            return sectionHeadeParagraphs;
        }
    }
}
