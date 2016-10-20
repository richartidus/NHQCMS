using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Archiving;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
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

            actionItemParagraphs.Add(CreateParagraph(recordActionItem));

            return actionItemParagraphs;
        }

        /// <summary>
        /// Creates a paragraog for the <see cref="RecordActionItem"/>.
        /// </summary>
        /// <param name="recordActionItem">The <see cref="RecordActionItem"/> to use.</param>
        /// <returns>The populated paragraph.</returns>
        private Paragraph CreateParagraph(RecordActionItem recordActionItem)
        {
            var actionItemParagraph = default(Paragraph);

            // Bold if this is a new action item.
            var actionItemStyleId = AgendaDocumentStyleInformation.ActionStyleId; // ActionItemStyleId
            if (recordActionItem.IsInitialRaising)
            {
                actionItemStyleId = AgendaDocumentStyleInformation.ActionBoldStyleId; // ActionItemBoldStyleId

                // Bold and Striked-through if action item has been discussed as well.
                if (recordActionItem.Discussed)
                {
                    actionItemStyleId = AgendaDocumentStyleInformation.ActionBoldStrikedThroughStyleId; // ActionItemBoldStrikedThroughStyleId
                }
            }

            // Striked-through if action item is not to be carried over.
            else if (recordActionItem.Discussed)
            {
                actionItemStyleId = AgendaDocumentStyleInformation.ActionStrikedThroughStyleId; // ActionItemStrikedThroughStyleId
            }


            /**
            // If links are required, then add colour.
            if (_withHyperlink)
            {
                runProperties.Color = new Color { Val = "242990" };
            }
            */


            // Setup text run.
            var text = new Run(new Text($"{recordActionItem.Meeting.Group.Name} Action Item {recordActionItem.FormattedNumber}"));

            // Setup pre-text run.
            var noteTheStatusOf = new Run(new Text("Note the status of ") { Space = SpaceProcessingModeValues.Preserve });

            // Create the default paragraph.
            actionItemParagraph = new Paragraph(noteTheStatusOf, text);

            // Should we include hyperlink?
            if (_withHyperlink)
            {
                var documentName = $"{NumberOrdinal.Ordinal(recordActionItem.Meeting.Number)} {recordActionItem.Meeting.Group.Name} Meeting Action Item Status List.docx";
                var fileLocationRelativeToDocument = $@"../../{MeetingZipDirectoryStructure.AgendaDirectory_ActionItemList}/{documentName}";
                var fileUri = new Uri($"{fileLocationRelativeToDocument}#{recordActionItem.Id}", UriKind.RelativeOrAbsolute);
                var fileHyperlink = _document.AddHyperLinkRelationshipToDocument(fileUri, true, $"ai{recordActionItem.Id.ToString()}");

                // Update paragraph with hyperlink.
                actionItemParagraph = new Paragraph(noteTheStatusOf, new Hyperlink(text)
                {
                    Id = fileHyperlink.Id
                });
            }

            // Set the reference style.
            actionItemParagraph.ParagraphProperties = new ParagraphProperties
            {
                ParagraphStyleId = new ParagraphStyleId { Val = actionItemStyleId }
            };

            return actionItemParagraph;
        }
    }
}
