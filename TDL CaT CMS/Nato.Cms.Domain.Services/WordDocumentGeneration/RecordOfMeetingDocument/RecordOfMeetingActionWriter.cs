using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument
{
    /// <summary>
    /// Writer for <see cref="RecordAction"/>s.
    /// </summary>
    internal class RecordOfMeetingActionWriter : INatoReportContentWriter<RecordAction>
    {
        /// <summary>
        /// Generate the <see cref="RecordAction"/> paragraphs.
        /// </summary>
        /// <param name="reportAction">The <see cref="RecordAction"/> to use.</param>
        /// <returns>The <see cref="RecordAction"/> paragraphs.</returns>
        public List<Paragraph> WriteParagraph(RecordAction reportAction)
        {
            var actionParagraphs = new List<Paragraph>();

            // Bold if this is a new action.
            var actionStyleId = AgendaDocumentStyleInformation.ActionStyleId;
            if (reportAction.IsInitialRaising)
            {
                actionStyleId = AgendaDocumentStyleInformation.ActionBoldStyleId;

                // Bold and Striked-through if action has been discussed as well.
                if (reportAction.Discussed)
                {
                    actionStyleId = AgendaDocumentStyleInformation.ActionBoldStrikedThroughStyleId;
                }
            }

            // Striked-through if action has been discussed.
            else if (reportAction.Discussed)
            {
                actionStyleId = AgendaDocumentStyleInformation.ActionStrikedThroughStyleId;
            }

            // Add the action paragraph.
            actionParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportAction.Description, actionStyleId));

            // Are there any comments for the section header?
            if (string.IsNullOrEmpty(reportAction.Comments) == false)
            {
                // Add the default comment title.
                actionParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreate($"The {reportAction.ReportAgendaItem.Report_Section_Header.Report.Meeting.Group.Name}:"));

                // Split each comment paragraph, as these are numbered individually.
                var commentParagraphs = reportAction.Comments.Split(new[] { "\n" }, StringSplitOptions.None);
                foreach (var paragraph in commentParagraphs)
                {
                    // Add each comment paragaph, if its not empty.
                    if (string.IsNullOrWhiteSpace(paragraph) == false)
                    {
                        actionParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(paragraph, AgendaDocumentStyleInformation.CommentStyleId));
                    }
                }
            }

            return actionParagraphs;
        }
    }
}
