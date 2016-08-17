using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters
{
    internal class StandardAgendaActionItemWriter : IAgendaActionItemWriter
    {
        public List<Paragraph> WriteParagraph(AgendaActionItem agendaActionItem)
        {
            List<Paragraph> agendaItemParagraphs = new List<Paragraph>();
            Paragraph agendaItemParagraph = default(Paragraph);

            agendaItemParagraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                "Note the status of " +
                agendaActionItem.Meeting.Group.Name +
                " Action Item " +
                agendaActionItem.FormattedNumber,
                AgendaDocumentStyleInformation.ExistingAgendaItemStyleId);

            // Add Actionees (nations) to each of the meeting action items
            agendaItemParagraphs.Add(agendaItemParagraph);
            foreach (var nation in agendaActionItem.ExplicitlyIncludedActionees)
            {
                var includedNation =
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                        "- " + nation.Abbreviation,
                        AgendaDocumentStyleInformation.IndentedNationStyleId);
                agendaItemParagraphs.Add(includedNation);
            }

            // Add the deadline for the meeting action item
            var meetingDeadline =
                agendaActionItem.Meeting.Group.Meetings.Where(m => agendaActionItem.Deadline.Date <= m.End.Date)
                    .OrderBy(m => m.Start)
                    .FirstOrDefault();

            if (meetingDeadline != null)
            {
                var deadLine =
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                        "- " + NumberOrdinal.Ordinal(meetingDeadline.Number) + " " + meetingDeadline.Group.Name +
                        " Meeting",
                        AgendaDocumentStyleInformation.IndentedNationStyleId);
                agendaItemParagraphs.Add(deadLine);
            }

            return agendaItemParagraphs;
        }
    }
}
