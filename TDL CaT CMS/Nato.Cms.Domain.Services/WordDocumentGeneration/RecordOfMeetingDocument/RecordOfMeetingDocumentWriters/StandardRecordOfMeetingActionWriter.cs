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
            if (reportAction.IsDeleted)
            {
                if (reportAction.ItemWasAddedAtMeeting(reportAction.ReportAgendaItem.Report_Section_Header.Report.Meeting.Id))
                {
                    returnValue.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportAction.Description,
                        AgendaDocumentStyleInformation.NewActionStrikeThroughItemStyleId));
                    if (!string.IsNullOrEmpty(reportAction.FreeText))
                    {
                        returnValue.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportAction.FreeText, AgendaDocumentStyleInformation.FreeTextId));
                    }

                }
                else
                {
                    returnValue.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportAction.Description,
                        AgendaDocumentStyleInformation.ActionStrikeThroughItemStyleId));
                    if (!string.IsNullOrEmpty(reportAction.FreeText))
                    {
                        returnValue.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportAction.FreeText, AgendaDocumentStyleInformation.FreeTextId));
                    }
                }
            }
            else
            {
                if (reportAction.ItemWasAddedAtMeeting(reportAction.ReportAgendaItem.Report_Section_Header.Report.Meeting.Id))
                {
                    returnValue.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportAction.Description,
                        AgendaDocumentStyleInformation.NewAgendaItemStyleId));
                    if (!string.IsNullOrEmpty(reportAction.FreeText))
                    {
                        returnValue.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportAction.FreeText, AgendaDocumentStyleInformation.FreeTextId));
                    }

                }
                else
                {
                    returnValue.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportAction.Description,
                        AgendaDocumentStyleInformation.ExistingAgendaItemStyleId));
                    if (!string.IsNullOrEmpty(reportAction.FreeText))
                    {
                        returnValue.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportAction.FreeText, AgendaDocumentStyleInformation.FreeTextId));
                    }
                }
            }

            return returnValue;
        }
    }
}
