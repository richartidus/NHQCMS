using System;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Services.Archiving;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeeting
{
    /// <summary>
    /// Writer for <see cref="RecordAction"/>s.
    /// </summary>
    internal class RecordOfMeetingActionWriter : IDocumentContentWriter<RecordAction>
    {
        /// <summary>
        /// The document to populate.
        /// </summary>
        private readonly WordprocessingDocumentFacade _document;

        /// <summary>
        /// Whether to include hyperlink.
        /// </summary>
        private readonly bool _withHyperlink;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordOfMeetingActionWriter"/> class.
        /// </summary>
        /// <param name="document">The document to populate.</param>
        /// <param name="withHyperlink">Whether to include hyperlink.</param>
        public RecordOfMeetingActionWriter(WordprocessingDocumentFacade document, bool withHyperlink = false)
        {
            _document = document;
            _withHyperlink = withHyperlink;
        }

        /// <summary>
        /// Generate the <see cref="RecordAction"/> paragraphs.
        /// </summary>
        /// <param name="recordAction">The <see cref="RecordAction"/> to use.</param>
        /// <returns>The <see cref="RecordAction"/> paragraphs.</returns>
        public List<Paragraph> WriteParagraph(RecordAction recordAction)
        {
            var actionParagraphs = new List<Paragraph>();

            // Add the action description as the paragraph if not related to action item.
            if (recordAction.RecordActionItem == null)
            {
                actionParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(recordAction.Description, StandardDocumentStyleInformation.ActionBoldStyleId));
            }
            else
            {
                // Create the title paragraph.
                var actionItemTitleParagraph = new Paragraph(
                    new Run(new Text("Note the status of")),
                    CreateTextSpace(),
                    GenerateActionItemTitleLink(recordAction.RecordActionItem));
                actionItemTitleParagraph.ParagraphProperties = new ParagraphProperties
                {
                    ParagraphStyleId = new ParagraphStyleId { Val = StandardDocumentStyleInformation.ActionBoldStyleId }
                };
                WordprocessingMLHelper.AddBookmark(actionItemTitleParagraph, $"ai{recordAction.RecordActionItem.FormattedNumber}");
                actionParagraphs.Add(actionItemTitleParagraph);

                // Add the action item details.
                var actionItemActioneeDeadlineParagraph = new Paragraph(GenerateActionItemDetails(recordAction.RecordActionItem.CarriedOverFrom));
                actionItemActioneeDeadlineParagraph.ParagraphProperties = new ParagraphProperties
                {
                    ParagraphStyleId = new ParagraphStyleId { Val = StandardDocumentStyleInformation.ActionItemDetailBoldStyleId }
                };
                actionParagraphs.Add(actionItemActioneeDeadlineParagraph);
            }

            // Has the action has an associated to action item that is still open? If so then this action item is being retained.
            var actionItemRetained = recordAction.RecordActionItem != null && recordAction.RecordActionItem.State == AgendaItemElementState.Open;

            // Do we have any comments, or is the action associated to action item that is still open after being discussed.
            if (recordAction.Comments.Any() || actionItemRetained)
            {
                // Add the default comment title.
                actionParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreate($"The {recordAction.RecordAgendaItem.RecordSectionHeader.Record.Meeting.Group.Name}:"));

                // Add each comment paragraph.
                foreach (var actionComment in recordAction.Comments.OrderBy(comment => comment.Position))
                {
                    // Add the comment if not related to an action item.
                    if (actionComment.RecordActionItem == null)
                    {
                        actionParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(actionComment.Comment, StandardDocumentStyleInformation.CommentStyleId));
                    }
                    else
                    {
                        // Generate pre and post fixes for the action item title.
                        var isNewActionItem = actionComment.RecordActionItemState == AgendaItemElementState.Open && actionComment.RecordActionItem.IsInitialRaising;
                        var actionItemStatus = "CLOSED";
                        if (actionComment.RecordActionItemState == AgendaItemElementState.Open)
                        {
                            actionItemStatus = isNewActionItem ? "ESTABLISHED" : "REOPENED";
                        }

                        var actionItemPrefixRun = new Run(new Text("agreed"));
                        if (isNewActionItem)
                        {
                            actionItemPrefixRun.Append(
                                new Run(
                                    CreateTextSpace(),
                                    new Run(new RunProperties() { Bold = new Bold { Val = true } }, new Text("new"))));
                        }

                        var actionItemPostfixRun = new Run(
                            new Run(new Text("to be")),
                            CreateTextSpace(),
                            new Run(new RunProperties() { Bold = new Bold { Val = true } }, new Text(actionItemStatus)),
                            new Run(new Text(".")));

                        // Create the title paragraph.
                        var actionItemTitleParagraph = new Paragraph(
                            actionItemPrefixRun,
                            CreateTextSpace(),
                            new Run(new RunProperties() { Bold = new Bold { Val = true } }, GenerateActionItemTitleLink(actionComment.RecordActionItem)),
                            CreateTextSpace(),
                            actionItemPostfixRun);
                        actionItemTitleParagraph.ParagraphProperties = new ParagraphProperties
                        {
                            ParagraphStyleId = new ParagraphStyleId { Val = StandardDocumentStyleInformation.CommentStyleId }
                        };

                        if (isNewActionItem)
                        {
                            WordprocessingMLHelper.AddBookmark(actionItemTitleParagraph, $"ai{actionComment.RecordActionItem.FormattedNumber}");
                        }

                        // Also add the action item details if it is new.
                        if (isNewActionItem)
                        {
                            actionItemTitleParagraph.Append(new Break());
                            actionItemTitleParagraph.Append(new Break());
                            actionItemTitleParagraph.Append(GenerateActionItemDetails(actionComment.RecordActionItem));
                        }

                        // Add the paragraph.
                        actionParagraphs.Add(actionItemTitleParagraph);
                    }
                }

                // Is the action's related action item is still open, then add retained comment.
                if (actionItemRetained)
                {
                    var actionItemTitleParagraph = new Paragraph(
                        new Run(new Text("agreed")),
                        CreateTextSpace(),
                        new Run(new RunProperties() { Bold = new Bold { Val = true } }, GenerateActionItemTitleLink(recordAction.RecordActionItem)),
                        CreateTextSpace(),
                        new Run(new Text("to be")),
                        CreateTextSpace(),
                        new Run(new RunProperties() { Bold = new Bold { Val = true } }, new Text("RETAINED")),
                        CreateTextSpace(),
                        new Run(new Text("as")),
                        CreateTextSpace(),
                        new Run(new RunProperties() { Bold = new Bold { Val = true } }, new Text("OPEN")),
                        new Run(new Text($", with a new deadline of {recordAction.RecordActionItem.Deadline.Date.ToString("dd-MMM-yyyy")}.")));

                    actionItemTitleParagraph.ParagraphProperties = new ParagraphProperties
                    {
                        ParagraphStyleId = new ParagraphStyleId { Val = StandardDocumentStyleInformation.CommentStyleId }
                    };
                    actionParagraphs.Add(actionItemTitleParagraph);
                }
            }

            return actionParagraphs;
        }

        /// <summary>
        /// Generates a paragraph for the <see cref="RecordActionItem"/> title link.
        /// </summary>
        /// <param name="recordActionItem">The <see cref="RecordActionItem"/> to use.</param>
        /// <returns>The generated parapgraph.</returns>
        private OpenXmlElement GenerateActionItemTitleLink(RecordActionItem recordActionItem)
        {
            // Add the action item as the paragraph.
            var actionItemName = $"{recordActionItem.Meeting.Group.Name} Action Item {recordActionItem.FormattedNumber}";

            // Create default action item name run.
            OpenXmlElement actionItemNameRun = new Run(new Text(actionItemName));

            // Should we include hyperlink?
            if (_withHyperlink)
            {
                var documentName = $"{NumberOrdinal.Ordinal(recordActionItem.Meeting.Number)} {recordActionItem.Meeting.Group.Name} Meeting Action Item Status List.docx";
                var fileLocationRelativeToDocument = $@"../../{MeetingZipDirectoryStructure.AgendaDirectoryActionItemStatusList}/{documentName}";
                var fileUri = new Uri($"{fileLocationRelativeToDocument}#ai{recordActionItem.FormattedNumber}", UriKind.RelativeOrAbsolute);
                var fileHyperlink = _document.AddHyperLinkRelationshipToDocument(fileUri, true);

                // Update action item name run with hyperlink.
                actionItemNameRun = new Hyperlink(new Run(new Text(actionItemName)))
                {
                    Id = fileHyperlink.Id
                };
            }

            return actionItemNameRun;
        }

        /// <summary>
        /// Generates a paragraph for the <see cref="BaseActionItem"/> details.
        /// </summary>
        /// <param name="baseActionItem">The <see cref="BaseActionItem"/> to use.</param>
        /// <returns>The generated paragraph.</returns>
        private List<OpenXmlElement> GenerateActionItemDetails(BaseActionItem baseActionItem)
        {
            // Calculate actionees.
            var actionees = "Nations and SCs";
            if (baseActionItem.IncludeAllActionees == false)
            {
                actionees = string.Join(", ", baseActionItem.ExplicitlyIncludedActionees.Select(actionee => actionee.Abbreviation).ToArray());
            }

            // Calculate Self Exempt actionees.
            var selfExemptActionees = "No Self-Exempt";
            if (baseActionItem.SelfExemptedActionees.Any() && baseActionItem.SelfExemptedActionees != null)
            {
                selfExemptActionees = string.Join(", ", baseActionItem.SelfExemptedActionees.Select(actionee => actionee.Abbreviation).ToArray());
            }

            // Add the actionees/deadline.
            return new List<OpenXmlElement>
            {
                new Run(new Text(baseActionItem.Description)),
                new Break(),
                new Run(new Text($"- {actionees}")),
                new Break(),
                new Run(new Text($"Self Exempt - {selfExemptActionees}")),
                new Break(),
                new Run(new Text($"- {baseActionItem.Deadline.Date.ToString("dd-MMM-yyyy")}"))
            };
        }

        /// <summary>
        /// Create a text space between words.
        /// </summary>
        /// <returns>A text space.</returns>
        private Run CreateTextSpace()
        {
            return new Run(new Text(" ") { Space = SpaceProcessingModeValues.Preserve });
        }
    }
}
