using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    /// <summary>
    /// Writer for <see cref="AgendaSectionHeader"/>s.
    /// </summary>
    internal class AgendaSectionHeaderWriter : IDocumentContentWriter<AgendaSectionHeader>
    {
        /// <summary>
        /// Generate the <see cref="AgendaSectionHeader"/> paragraphs.
        /// </summary>
        /// <param name="agendaSectionHeader">The <see cref="AgendaSectionHeader"/> to use.</param>
        /// <returns>The <see cref="AgendaSectionHeader"/> paragraphs.</returns>
        public List<Paragraph> WriteParagraph(AgendaSectionHeader agendaSectionHeader)
        {
            var sectionHeadeParagraphs = new List<Paragraph>();

            // Add the section header paragraph.
            sectionHeadeParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(agendaSectionHeader.Name.ToUpper(), StandardDocumentStyleInformation.SectionHeaderStyleId));

            return sectionHeadeParagraphs;
        }
    }
}
