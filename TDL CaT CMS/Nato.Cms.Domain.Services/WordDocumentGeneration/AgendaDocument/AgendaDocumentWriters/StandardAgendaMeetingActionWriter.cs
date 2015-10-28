using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters
{
    class StandardAgendaMeetingActionWriter : IMeetingActionWriter
    {
        /// <summary>
        /// Partial fix - though no Action Items in the system yet!
        /// </summary>
        /// <param name="meetingAction"></param>
        /// <returns></returns>
        public List<Paragraph> WriteParagraph(AgendaAction meetingAction)
        {
            List<Paragraph> meetingActionParagraphs = new List<Paragraph>();

            Paragraph meetingActionParagraph = default(Paragraph);


            if (meetingAction.ItemWasAddedAtMeeting(meetingAction.Agenda_Item.Section_Header.Meeting.Id))
            {
                meetingActionParagraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(meetingAction.Description, AgendaDocumentStyleInformation.NewAgendaReferenceStyleId);
            }
            else
            {
                meetingActionParagraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(meetingAction.Description, AgendaDocumentStyleInformation.ExistingAgendaItemStyleId);                
            }

            meetingActionParagraphs.Add(meetingActionParagraph);

            return meetingActionParagraphs;
        }
    }
}
