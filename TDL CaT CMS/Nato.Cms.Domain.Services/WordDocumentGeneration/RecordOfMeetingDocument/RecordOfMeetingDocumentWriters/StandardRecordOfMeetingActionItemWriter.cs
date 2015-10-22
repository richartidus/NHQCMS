using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters
{
    class StandardRecordOfMeetingActionItemWriter : IROMMeetingActionItemWriter
    {
        public List<Paragraph> WriteParagraph(MeetingActionItem meetingActionItem)
        {
            var returnValue = new List<Paragraph>();
            if (meetingActionItem.ItemWasAddedAtMeeting(meetingActionItem.ReportAgendaItem.Report_Section_Header.Report.Meeting.Id))
            {
                returnValue.Add(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                        meetingActionItem.Meeting.Number + "/" + meetingActionItem.ActionItem.ActionItemNumber + " " +
                        meetingActionItem.Description, AgendaDocumentStyleInformation.NewAgendaReferenceStyleId));
            }
            else
            {
                returnValue.Add(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                        meetingActionItem.Meeting.Number + "/" + meetingActionItem.ActionItem.ActionItemNumber + " " +
                        meetingActionItem.Description, AgendaDocumentStyleInformation.MeetingActionStyleId));
            }
            return returnValue;
        }
    }
}
