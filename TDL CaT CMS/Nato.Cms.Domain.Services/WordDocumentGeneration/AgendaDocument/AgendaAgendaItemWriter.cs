using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    /// <summary>
    /// Writer for <see cref="AgendaAgendaItem"/>s.
    /// </summary>
    internal class AgendaAgendaItemWriter : IDocumentContentWriter<AgendaAgendaItem>
    {
        /// <summary>
        /// Generate the <see cref="AgendaAgendaItem"/> paragraphs.
        /// </summary>
        /// <param name="agendaAgendaItem">The <see cref="AgendaAgendaItem"/> to use.</param>
        /// <returns>The <see cref="AgendaAgendaItem"/> paragraphs.</returns>
        public List<Paragraph> WriteParagraph(AgendaAgendaItem agendaAgendaItem)
        {
            var agendaItemParagraphs = new List<Paragraph>();

            // Add the agenda item paragraph.
            agendaItemParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(agendaAgendaItem.Name, StandardDocumentStyleInformation.AgendaItemStyleId));

            return agendaItemParagraphs;
        }
    }
}
