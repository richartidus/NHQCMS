using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters
{
    internal class StandardAgendaActionItemWriter : IAgendaActionItemWriter
    {
        public List<Paragraph> WriteParagraph(MeetingActionItem actionItem)
        {
            List<Paragraph> agendaItemParagraphs = new List<Paragraph>();
            Paragraph agendaItemParagraph = default(Paragraph);

            agendaItemParagraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                "Note the status of " +
                actionItem.Meeting.Group.Name +
                " Action Item " +
                actionItem.IntroducedAtMeeting.Number +
                "/" +
                actionItem.ActionItem.ActionItemNumber, 
                AgendaDocumentStyleInformation.ExistingAgendaItemStyleId);

            // Add Actionees (nations) to each of the meeting action items
            agendaItemParagraphs.Add(agendaItemParagraph);
            foreach (var nation in actionItem.ListOfNations)
            {
                if (nation.IsIncluded)
                {
                    var includedNation =
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                            "- " + nation.DocumentOwner.Abbreviation, 
                            AgendaDocumentStyleInformation.IndentedNationStyleId);
                    agendaItemParagraphs.Add(includedNation);
                }
            }

            // Add the deadline for the meeting action item
            var meetingDeadline =
                actionItem.Meeting.Group.Meetings.Where(m => actionItem.Deadline.Date <= m.End.Date)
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
