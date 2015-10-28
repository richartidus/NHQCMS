using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters
{
    class StandardAgendaActionItemWriter : IAgendaActionItemWriter
    {
        public List<Paragraph> WriteParagraph(MeetingActionItem actionItem)
        {
            List<Paragraph> agendaItemParagraphs = new List<Paragraph>();
            Paragraph agendaItemParagraph = default(Paragraph);

            if (actionItem.ItemWasAddedAtMeeting(actionItem.AgendaItem.Section_Header.Meeting.Id))
            {
                agendaItemParagraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(actionItem.Meeting.Number + "/" + actionItem.ActionItem.ActionItemNumber + " " + actionItem.Description, AgendaDocumentStyleInformation.NewAgendaReferenceStyleId);
            }
            else
            {
                agendaItemParagraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(actionItem.Meeting.Number + "/" + actionItem.ActionItem.ActionItemNumber + " " + actionItem.Description, AgendaDocumentStyleInformation.ExistingAgendaItemStyleId);
            }
            
            agendaItemParagraphs.Add(agendaItemParagraph);
            return agendaItemParagraphs;
        }
    }
}
