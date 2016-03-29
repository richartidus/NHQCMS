using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters
{
    class StandardAgendaActionItemWriter : IAgendaActionItemWriter
    {
        public List<Paragraph> WriteParagraph(MeetingActionItem actionItem)
        {
            List<Paragraph> agendaItemParagraphs = new List<Paragraph>();
            Paragraph agendaItemParagraph = default(Paragraph);

            if (actionItem.ItemWasAddedAtMeeting(actionItem.Meeting))
            {
                agendaItemParagraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                    "New " +
                    actionItem.Meeting.Group.Name +
                    " Action Item " +
                    actionItem.IntroducedAtMeeting.Number +
                    "/" +
                    actionItem.ActionItem.ActionItemNumber,
                    AgendaDocumentStyleInformation.NewAgendaReferenceStyleId
                    );
            }
            else
            {
                agendaItemParagraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(actionItem.Meeting.Group.Name +
                    " Action Item " +
                    actionItem.IntroducedAtMeeting.Number +
                    "/" +
                    actionItem.ActionItem.ActionItemNumber,
                    AgendaDocumentStyleInformation.MeetingActionStyleId);
            }

            agendaItemParagraphs.Add(agendaItemParagraph);
            return agendaItemParagraphs;
        }
    }
}
