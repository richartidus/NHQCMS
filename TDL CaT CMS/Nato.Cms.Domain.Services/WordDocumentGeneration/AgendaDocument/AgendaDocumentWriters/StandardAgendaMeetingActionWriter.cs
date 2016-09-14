using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters
{
    internal class StandardAgendaMeetingActionWriter : IMeetingActionWriter
    {
        public List<Paragraph> WriteParagraph(AgendaAction meetingAction)
        {
            List<Paragraph> meetingActionParagraphs = new List<Paragraph>();

            Paragraph meetingActionParagraph = default(Paragraph);

            if (meetingAction.ItemWasAddedAtMeeting(meetingAction.Agenda_Item.Section_Header.Meeting.Id))
            {
                meetingActionParagraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                    meetingAction.Description,
                    AgendaDocumentStyleInformation.NewAgendaItemStyleId);
            }
            else
            {
                meetingActionParagraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                    meetingAction.Description,
                    AgendaDocumentStyleInformation.ExistingAgendaItemStyleId);
            }

            meetingActionParagraphs.Add(meetingActionParagraph);

            return meetingActionParagraphs;
        }
    }
}
