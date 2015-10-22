using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters
{
    class StandardRecordOfMeetingActionWriter : IROMActionWriter
    {
        public List<Paragraph> WriteParagraph(ReportAction reportAction)
        {
            var returnValue = new List<Paragraph>();
            if (reportAction.ItemWasAddedAtMeeting(reportAction.ReportAgendaItem.Report_Section_Header.Report.Meeting.Id))
            {
                returnValue.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportAction.Description,
                    AgendaDocumentStyleInformation.NewAgendaReferenceStyleId));
                if (!string.IsNullOrEmpty(reportAction.FreeText))
                {
                    returnValue.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportAction.FreeText,
                        AgendaDocumentStyleInformation.NewAgendaReferenceStyleId));
                }

            }
            else
            {
                returnValue.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportAction.Description,
                    AgendaDocumentStyleInformation.MeetingActionStyleId));
                if (!string.IsNullOrEmpty(reportAction.FreeText))
                {
                    returnValue.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportAction.FreeText,
                        AgendaDocumentStyleInformation.MeetingActionStyleId));
                }
            }
            return returnValue;
        }
    }
}
