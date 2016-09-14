using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters
{
    internal class StandardRecordOfMeetingActionWriter : IROMActionWriter
    {
        public List<Paragraph> WriteParagraph(RecordAction reportAction)
        {
            var returnValue = new List<Paragraph>();
            if (reportAction.IsDeleted)
            {
                if (
                    reportAction.ItemWasAddedAtMeeting(
                        reportAction.ReportAgendaItem.Report_Section_Header.Report.Meeting.Id))
                {
                    returnValue.Add(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                            reportAction.Description,
                            AgendaDocumentStyleInformation.NewActionStrikeThroughItemStyleId));
                }
                else
                {
                    returnValue.Add(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                            reportAction.Description,
                            AgendaDocumentStyleInformation.ActionStrikeThroughItemStyleId));
                }
            }
            else
            {
                if (
                    reportAction.ItemWasAddedAtMeeting(
                        reportAction.ReportAgendaItem.Report_Section_Header.Report.Meeting.Id))
                {
                    returnValue.Add(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                            reportAction.Description,
                            AgendaDocumentStyleInformation.NewAgendaItemStyleId));
                }
                else
                {
                    returnValue.Add(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                            reportAction.Description,
                            AgendaDocumentStyleInformation.ExistingAgendaItemStyleId));
                }
            }

            if (!string.IsNullOrEmpty(reportAction.FreeText))
            {
                var freeTextParagraphs = reportAction.FreeText.Split(new[] { "\n" }, StringSplitOptions.None);

                returnValue.Add(
                    WordprocessingMLHelper.QuickParagraphCreate(
                        string.Format(
                            "The {0}:",
                            reportAction.ReportAgendaItem.Report_Section_Header.Report.Meeting.Group.Name)));

                foreach (var paragraph in freeTextParagraphs)
                {
                    if (!string.IsNullOrWhiteSpace(paragraph))
                    {
                        returnValue.Add(
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(paragraph, "ListParagraph"));
                    }
                }
            }

            return returnValue;
        }
    }
}
