using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeeting
{
    /// <summary>
    /// Writer for <see cref="RecordAction"/>s.
    /// </summary>
    internal class RecordOfMeetingActionWriter : IDocumentContentWriter<RecordAction>
    {
        /// <summary>
        /// Generate the <see cref="RecordAction"/> paragraphs.
        /// </summary>
        /// <param name="recordAction">The <see cref="RecordAction"/> to use.</param>
        /// <returns>The <see cref="RecordAction"/> paragraphs.</returns>
        public List<Paragraph> WriteParagraph(RecordAction recordAction)
        {
            var actionParagraphs = new List<Paragraph>();

            //// TODO: If action is related to action item, format description with actionees/deadline instead!
            // Add the action paragraph.
            actionParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(recordAction.Description, StandardDocumentStyleInformation.ActionBoldStyleId));

            // Are there any comments for the action?
            if (recordAction.Comments.Any())
            {
                // Add the default comment title.
                actionParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreate($"The {recordAction.RecordAgendaItem.RecordSectionHeader.Record.Meeting.Group.Name}:"));

                // Add each comment paragraph.
                foreach (var actionComment in recordAction.Comments)
                {
                    // Is the comment related to an action item?
                    if (actionComment.RecordActionItem != null)
                    {
                        //// TODO: Format as Action Item
                        actionParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(actionComment.Comment, StandardDocumentStyleInformation.CommentStyleId));
                    }
                    else
                    {
                        actionParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(actionComment.Comment, StandardDocumentStyleInformation.CommentStyleId));
                    }
                }
            }

            //// TODO: If action is associated to action item, and it is still open after being discussed then add line here to be RETAIN!

            return actionParagraphs;
        }
    }
}
