using System;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Services.Archiving;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    /// <summary>
    /// Writer for <see cref="AgendaAction"/>s.
    /// </summary>
    internal class AgendaActionWriter : IDocumentContentWriter<AgendaAction>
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
        /// Initializes a new instance of the <see cref="AgendaActionWriter"/> class.
        /// </summary>
        /// <param name="document">The document to populate.</param>
        /// <param name="withHyperlink">Whether to include hyperlink.</param>
        public AgendaActionWriter(WordprocessingDocumentFacade document, bool withHyperlink = false)
        {
            _document = document;
            _withHyperlink = withHyperlink;
        }

        /// <summary>
        /// Generate the <see cref="AgendaAction"/> paragraphs.
        /// </summary>
        /// <param name="agendaAction">The <see cref="AgendaAction"/> to use.</param>
        /// <returns>The <see cref="AgendaAction"/> paragraphs.</returns>
        public List<Paragraph> WriteParagraph(AgendaAction agendaAction)
        {
            var actionParagraphs = new List<Paragraph>();

            // Add the action description as the paragraph if not related to action item.
            if (agendaAction.AgendaActionItem == null)
            {
                actionParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(agendaAction.Description, StandardDocumentStyleInformation.ActionStyleId));
            }
            else
            {
                // Add the action item as the paragraph.
                var actionItemName = $"{agendaAction.AgendaActionItem.Meeting.Group.Name} Action Item {agendaAction.AgendaActionItem.FormattedNumber}";

                // Create default action iten name run.
                OpenXmlElement actionItemNameRun = new Run(new Text(actionItemName));

                // Should we include hyperlink?
                if (_withHyperlink)
                {
                    var documentName = $"{NumberOrdinal.Ordinal(agendaAction.AgendaActionItem.Meeting.Number)} {agendaAction.AgendaActionItem.Meeting.Group.Name} Meeting Action Item Status List.docx";
                    var fileLocationRelativeToDocument = $@"../../{MeetingZipDirectoryStructure.AgendaDirectoryActionItemStatusList}/{documentName}";
                    var fileUri = new Uri($"{fileLocationRelativeToDocument}#ai{agendaAction.AgendaActionItem.FormattedNumber}", UriKind.RelativeOrAbsolute);
                    var fileHyperlink = _document.AddHyperLinkRelationshipToDocument(fileUri, true);

                    // Update action item name run with hyperlink.
                    actionItemNameRun = new Hyperlink(new Run(new Text(actionItemName)))
                    {
                        Id = fileHyperlink.Id
                    };
                }

                // Create the title paragraph.
                var actionItemPrefixRun = new Run(new Text("Note the status of"));
                var actionItemTitleParagraph = new Paragraph(actionItemPrefixRun, CreateTextSpace(), actionItemNameRun);
                actionItemTitleParagraph.ParagraphProperties = new ParagraphProperties
                {
                    ParagraphStyleId = new ParagraphStyleId { Val = StandardDocumentStyleInformation.ActionStyleId }
                };
                WordprocessingMLHelper.AddBookmark(actionItemTitleParagraph, $"ai{agendaAction.AgendaActionItem.FormattedNumber}");
                actionParagraphs.Add(actionItemTitleParagraph);

                // Calculate actionees.
                var actionees = "Nations and SCs";
                if (agendaAction.AgendaActionItem.IncludeAllActionees == false)
                {
                    actionees = string.Join(", ", agendaAction.AgendaActionItem.ExplicitlyIncludedActionees.Select(actionee => actionee.Abbreviation).ToArray());
                }

                // Calculate Self Exempt actionees.
                var selfExemptActionees = "No Self-Exempt";
                if (agendaAction.AgendaActionItem.SelfExemptedActionees.Any() && agendaAction.AgendaActionItem.SelfExemptedActionees != null)
                {
                    selfExemptActionees = string.Join(", ", agendaAction.AgendaActionItem.SelfExemptedActionees.Select(actionee => actionee.Abbreviation).ToArray());
                }

                // Add the actionees/deadline.
                var actionItemActioneeDeadlineParagraph = new Paragraph(
                    new Run(new Text(agendaAction.AgendaActionItem.Description)),
                    new Break(),
                    new Run(new Text($"- {actionees}")),
                    new Break(),
                    new Run(new Text($"Self Exempt - {selfExemptActionees}")),
                    new Break(),
                    new Run(new Text($"- {agendaAction.AgendaActionItem.Deadline.Date.ToString("dd-MMM-yyyy")}")));
                actionItemActioneeDeadlineParagraph.ParagraphProperties = new ParagraphProperties
                {
                    ParagraphStyleId = new ParagraphStyleId { Val = StandardDocumentStyleInformation.ActionItemDetailStyleId }
                };
                actionParagraphs.Add(actionItemActioneeDeadlineParagraph);
            }

            return actionParagraphs;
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
