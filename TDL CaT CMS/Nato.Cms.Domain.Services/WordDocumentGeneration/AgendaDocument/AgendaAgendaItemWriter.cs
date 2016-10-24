using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    /// <summary>
    /// Writer for <see cref="AgendaItem"/>s.
    /// </summary>
    internal class AgendaAgendaItemWriter : IDocumentContentWriter<AgendaItem>
    {
        /// <summary>
        /// Generate the <see cref="AgendaItem"/> paragraphs.
        /// </summary>
        /// <param name="agendaAgendaItem">The <see cref="AgendaItem"/> to use.</param>
        /// <returns>The <see cref="AgendaItem"/> paragraphs.</returns>
        public List<Paragraph> WriteParagraph(AgendaItem agendaAgendaItem)
        {
            var agendaItemParagraphs = new List<Paragraph>();

            // Add the agenda item paragraph.
            agendaItemParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(agendaAgendaItem.Name, StandardDocumentStyleInformation.AgendaItemStyleId));

            return agendaItemParagraphs;
        }
    }
}
