using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    /// <summary>
    /// Writer for <see cref="SectionHeader"/>s.
    /// </summary>
    internal class AgendaSectionHeaderWriter : IDocumentContentWriter<SectionHeader>
    {
        /// <summary>
        /// Generate the <see cref="SectionHeader"/> paragraphs.
        /// </summary>
        /// <param name="agendaSectionHeader">The <see cref="SectionHeader"/> to use.</param>
        /// <returns>The <see cref="SectionHeader"/> paragraphs.</returns>
        public List<Paragraph> WriteParagraph(SectionHeader agendaSectionHeader)
        {
            var sectionHeadeParagraphs = new List<Paragraph>();

            // Add the section header paragraph.
            sectionHeadeParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(agendaSectionHeader.Name.ToUpper(), StandardDocumentStyleInformation.SectionHeaderStyleId));

            return sectionHeadeParagraphs;
        }
    }
}
