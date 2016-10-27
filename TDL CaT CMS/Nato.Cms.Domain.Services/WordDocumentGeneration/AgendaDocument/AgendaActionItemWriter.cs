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
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    /// <summary>
    /// Writer for <see cref="AgendaActionItem"/>s.
    /// </summary>
    internal class AgendaActionItemWriter : IDocumentContentWriter<AgendaActionItem>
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
        /// Initializes a new instance of the <see cref="AgendaActionItemWriter"/> class.
        /// </summary>
        /// <param name="document">The document to populate.</param>
        /// <param name="withHyperlink">Whether to include hyperlink.</param>
        public AgendaActionItemWriter(WordprocessingDocumentFacade document, bool withHyperlink = false)
        {
            _document = document;
            _withHyperlink = withHyperlink;
        }

        /// <summary>
        /// Generate the <see cref="AgendaActionItem"/> paragraphs.
        /// </summary>
        /// <param name="agendaActionItem">The <see cref="AgendaActionItem"/> to use.</param>
        /// <returns>The <see cref="AgendaActionItem"/> paragraphs.</returns>
        public List<Paragraph> WriteParagraph(AgendaActionItem agendaActionItem)
        {
            var actionItemParagraphs = new List<Paragraph>();

            // Default values.
            var actionItemName = $"{agendaActionItem.Meeting.Group.Name} Action Item {agendaActionItem.FormattedNumber}";
            var actionItemPrefixRun = new Run(new Text("Note the status of"));
            var actionItemPostfixRun = new Run();

            // Create default action iten name run.
            OpenXmlElement actionItemNameRun = new Run(new Text(actionItemName));

            // Should we include hyperlink?
            if (_withHyperlink)
            {
                var documentName = $"{NumberOrdinal.Ordinal(agendaActionItem.Meeting.Number)} {agendaActionItem.Meeting.Group.Name} Meeting Action Item Status List.docx";
                var fileLocationRelativeToDocument = $@"../../{MeetingZipDirectoryStructure.AgendaDirectoryActionItemStatusList}/{documentName}";
                var fileUri = new Uri($"{fileLocationRelativeToDocument}#{agendaActionItem.Id}", UriKind.RelativeOrAbsolute);
                var fileHyperlink = _document.AddHyperLinkRelationshipToDocument(fileUri, true, $"ai{agendaActionItem.Id.ToString()}");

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
                ParagraphStyleId = new ParagraphStyleId { Val = StandardDocumentStyleInformation.ActionStyleId }
            };
            actionItemParagraphs.Add(actionItemTitleParagraph);

            // Add the detail paragraph.
            actionItemParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(agendaActionItem.Description, StandardDocumentStyleInformation.ActionItemDetailStyleId));

            // Calculate actionees.
            var actionees = "Nations and SCs";
            if (agendaActionItem.IncludeAllActionees == false)
            {
                actionees = string.Join(", ", agendaActionItem.ExplicitlyIncludedActionees.Select(actionee => actionee.Abbreviation).ToArray());
            }

            // Add the actionees/deadline.
            var actionItemActioneeDeadlineParagraph = new Paragraph(
                new Run(new Text($"- {actionees}")),
                new Break(),
                new Run(new Text($"- {agendaActionItem.Deadline.Date.ToString("dd-MMM-yyyy")}")));
            actionItemActioneeDeadlineParagraph.ParagraphProperties = new ParagraphProperties
            {
                ParagraphStyleId = new ParagraphStyleId { Val = StandardDocumentStyleInformation.ActionItemDetailStyleId }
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
