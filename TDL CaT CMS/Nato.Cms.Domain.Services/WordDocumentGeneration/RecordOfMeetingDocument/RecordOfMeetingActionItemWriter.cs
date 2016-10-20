using System;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Archiving;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument
{
    /// <summary>
    /// Writer for <see cref="RecordActionItem"/>s.
    /// </summary>
    internal class RecordOfMeetingActionItemWriter : INatoReportContentWriter<RecordActionItem>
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
        /// Initializes a new instance of the <see cref="RecordOfMeetingActionItemWriter"/> class.
        /// </summary>
        /// <param name="document">The document to populate.</param>
        /// <param name="withHyperlink">Whether to include hyperlink.</param>
        public RecordOfMeetingActionItemWriter(WordprocessingDocumentFacade document, bool withHyperlink = false)
        {
            _document = document;
            _withHyperlink = withHyperlink;
        }

        /// <summary>
        /// Generate the <see cref="RecordActionItem"/> paragraphs.
        /// </summary>
        /// <param name="recordActionItem">The <see cref="RecordActionItem"/> to use.</param>
        /// <returns>The <see cref="RecordActionItem"/> paragraphs.</returns>
        public List<Paragraph> WriteParagraph(RecordActionItem recordActionItem)
        {
            var actionItemParagraphs = new List<Paragraph>();

            // Default values.
            var actionItemName = $"{recordActionItem.Meeting.Group.Name} Action Item {recordActionItem.FormattedNumber}";
            var actionItemPrefixRun = new Run(new Text("Note the status of"));
            var actionItemPostfixRun = new Run();

            // Update values if this is a new action item.
            var actionItemDetailStyleId = AgendaDocumentStyleInformation.ActionItemDetailBoldStyleId;
            if (recordActionItem.IsInitialRaising)
            {
                actionItemPrefixRun = new Run(
                    new Run(new RunProperties() { Bold = new Bold { Val = false } }, new Text("agreed")),
                    CreateTextSpace(),
                    new Run(new Text("new")));
                actionItemPostfixRun = new Run(
                    new Run(new RunProperties() { Bold = new Bold { Val = false } }, new Text("to be")),
                    CreateTextSpace(),
                    new Run(new Text("ESTABLISHED")));

                // Action item detail does not need to be bold.
                actionItemDetailStyleId = AgendaDocumentStyleInformation.ActionItemDetailStyleId;
            }

            // Create default action iten name run.
            OpenXmlElement actionItemNameRun = new Run(new Text(actionItemName));

            // Should we include hyperlink?
            if (_withHyperlink)
            {
                var documentName = $"{NumberOrdinal.Ordinal(recordActionItem.Meeting.Number)} {recordActionItem.Meeting.Group.Name} Meeting Action Item Status List.docx";
                var fileLocationRelativeToDocument = $@"../../{MeetingZipDirectoryStructure.AgendaDirectory_ActionItemList}/{documentName}";
                var fileUri = new Uri($"{fileLocationRelativeToDocument}#{recordActionItem.Id}", UriKind.RelativeOrAbsolute);
                var fileHyperlink = _document.AddHyperLinkRelationshipToDocument(fileUri, true, $"ai{recordActionItem.Id.ToString()}");

                // Update action item name run with hyperlink.
                actionItemNameRun = new Hyperlink(new Run(new Text(actionItemName)))
                {
                    Id = fileHyperlink.Id
                };
            }

            // Create the title paragraph.
            var actionItemTitleParagraph = new Paragraph(actionItemPrefixRun, CreateTextSpace(), actionItemNameRun, CreateTextSpace(), actionItemPostfixRun);
            actionItemTitleParagraph.ParagraphProperties = new ParagraphProperties
            {
                ParagraphStyleId = new ParagraphStyleId { Val = AgendaDocumentStyleInformation.ActionBoldStyleId }
            };
            actionItemParagraphs.Add(actionItemTitleParagraph);

            // Add the detail paragraph.
            actionItemParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(recordActionItem.Action, actionItemDetailStyleId));

            // Calculate actionees.
            var actionees = "Nations and SCs";
            if (recordActionItem.IncludeAllActionees == false)
            {
                actionees = string.Join(", ", recordActionItem.ExplicitlyIncludedActionees.Select(actionee => actionee.Abbreviation).ToArray());
            }

            // Add the actionees/deadline.
            var actionItemActioneeDeadlineParagraph = new Paragraph(
                new Run(new Text($"- {actionees}")),
                new Break(),
                new Run(new Text($"- {recordActionItem.Deadline.Date.ToString("dd-MMM-yyyy")}")));
            actionItemActioneeDeadlineParagraph.ParagraphProperties = new ParagraphProperties
            {
                ParagraphStyleId = new ParagraphStyleId { Val = actionItemDetailStyleId }
            };
            actionItemParagraphs.Add(actionItemActioneeDeadlineParagraph);

            return actionItemParagraphs;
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
