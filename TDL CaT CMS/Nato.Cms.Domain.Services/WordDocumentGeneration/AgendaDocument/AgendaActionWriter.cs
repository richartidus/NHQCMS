using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    /// <summary>
    /// Writer for <see cref="AgendaAction"/>s.
    /// </summary>
    internal class AgendaActionWriter : IDocumentContentWriter<AgendaAction>
    {
        /// <summary>
        /// Generate the <see cref="AgendaAction"/> paragraphs.
        /// </summary>
        /// <param name="agendaAction">The <see cref="AgendaAction"/> to use.</param>
        /// <returns>The <see cref="AgendaAction"/> paragraphs.</returns>
        public List<Paragraph> WriteParagraph(AgendaAction agendaAction)
        {
            var actionParagraphs = new List<Paragraph>();

            // Add the action paragraph.
            actionParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(agendaAction.Description, StandardDocumentStyleInformation.ActionStyleId));

            return actionParagraphs;
        }
    }
}
