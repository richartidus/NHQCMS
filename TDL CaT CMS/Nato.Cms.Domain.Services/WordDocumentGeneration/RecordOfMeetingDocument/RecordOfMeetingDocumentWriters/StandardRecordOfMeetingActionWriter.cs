using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters
{
    internal class StandardRecordOfMeetingActionWriter : IROMActionWriter
    {
        public List<Paragraph> WriteParagraph(RecordAction reportAction)
        {
            var returnValue = new List<Paragraph>();
            if (reportAction.Status == DiscussionStatus.Discussed)
            {
                if (reportAction.IsInitialRaising)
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
                if (reportAction.IsInitialRaising)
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

            if (!string.IsNullOrEmpty(reportAction.Comments))
            {
                var freeTextParagraphs = reportAction.Comments.Split(new[] { "\n" }, StringSplitOptions.None);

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
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(paragraph, AgendaDocumentStyleInformation.CommentStyleId));
                    }
                }
            }

            return returnValue;
        }
    }
}
