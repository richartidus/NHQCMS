using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters
{
    class StandardRecordOfMeetingActionItemWriter : IROMMeetingActionItemWriter
    {
        public bool m_WithLinks { get; set; }

        public WordprocessingDocumentFacade m_wordDocument { get; set; }


        public StandardRecordOfMeetingActionItemWriter(WordprocessingDocumentFacade wordDocument, bool withLinks = false)
        {
            m_WithLinks = withLinks;
            m_wordDocument = wordDocument;
        }


        public List<Paragraph> WriteParagraph(MeetingActionItem meetingActionItem)
        {
            var returnValue = new List<Paragraph>();
            if (meetingActionItem.Status == "Discussed")
            {
                if (meetingActionItem.ItemWasAddedAtMeeting(meetingActionItem.ReportAgendaItem.Report_Section_Header.Report.Meeting.Id))
                {
                    returnValue.Add(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                            "New " + meetingActionItem.Meeting.Group.Name + " " +
                            meetingActionItem.Description + " " +
                            meetingActionItem.IntroducedAtMeeting.Number + "/" + meetingActionItem.ActionItem.ActionItemNumber,
                            AgendaDocumentStyleInformation.NewActionStrikeThroughItemStyleId));
                }
                else
                {
                    returnValue.Add(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                            meetingActionItem.Meeting.Group.Name + " " +
                            meetingActionItem.Description + " " +
                            meetingActionItem.IntroducedAtMeeting.Number + "/" + meetingActionItem.ActionItem.ActionItemNumber,
                            AgendaDocumentStyleInformation.ActionStrikeThroughItemStyleId));
                }
            }
            else
            {
                if (meetingActionItem.ItemWasAddedAtMeeting(meetingActionItem.ReportAgendaItem.Report_Section_Header.Report.Meeting.Id))
                {
                    returnValue.Add(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                            "New " + meetingActionItem.Meeting.Group.Name + " " +
                            meetingActionItem.Description + " " +
                            meetingActionItem.IntroducedAtMeeting.Number + "/" + meetingActionItem.ActionItem.ActionItemNumber,
                            AgendaDocumentStyleInformation.NewAgendaItemStyleId));
                }
                else
                {
                    returnValue.Add(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                            meetingActionItem.Meeting.Group.Name + " " +
                            meetingActionItem.Description + " " +
                            meetingActionItem.IntroducedAtMeeting.Number + "/" + meetingActionItem.ActionItem.ActionItemNumber,
                            AgendaDocumentStyleInformation.ExistingAgendaItemStyleId));
                }
            }

            return returnValue;
        }

    }
}
