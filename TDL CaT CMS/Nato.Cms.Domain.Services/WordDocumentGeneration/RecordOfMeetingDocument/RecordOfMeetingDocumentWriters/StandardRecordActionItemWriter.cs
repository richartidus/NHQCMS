using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Archiving;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters
{
    /// <summary>
    /// A standard implementation of a writer for <see cref="RecordActionItem"/>s.
    /// </summary>
    internal class StandardRecordActionItemWriter : INatoReportContentWriter<RecordActionItem>
    {
        /// <summary>
        /// The document to populate.
        /// </summary>
        private readonly WordprocessingDocumentFacade _wordDocument;

        /// <summary>
        /// Whether to include links in the document.
        /// </summary>
        private readonly bool _withLinks;

        /// <summary>
        /// Initializes a new instance of the <see cref="StandardRecordActionItemWriter"/> class.
        /// </summary>
        /// <param name="wordDocument">The document to populate.</param>
        /// <param name="withLinks">Whether to include links in the document.</param>
        public StandardRecordActionItemWriter(WordprocessingDocumentFacade wordDocument, bool withLinks = false)
        {
            _wordDocument = wordDocument;
            _withLinks = withLinks;
        }

        /// <summary>
        /// Writes a paragraph for the <see cref="RecordActionItem"/> item.
        /// </summary>
        /// <param name="recordActionItem">The <see cref="RecordActionItem"/> item to use.</param>
        /// <returns>The populated paragraph.</returns>
        public List<Paragraph> WriteParagraph(RecordActionItem recordActionItem)
        {
            var returnValue = new List<Paragraph>();

            returnValue.Add(CreateParagraph(recordActionItem));

            return returnValue;
        }

        /// <summary>
        /// Creates a paragraog for the <see cref="RecordActionItem"/>.
        /// </summary>
        /// <param name="recordActionItem">The <see cref="RecordActionItem"/> to use.</param>
        /// <returns>The populated paragraph.</returns>
        private Paragraph CreateParagraph(RecordActionItem recordActionItem)
        {
            var returnValue = default(Paragraph);

            // Setup inner paragraph details.
            var run = new Run();
            var runProperties = new RunProperties();
            var colour = new Color { Val = "242990" };
            var bold = new Bold();
            var strike = new Strike();

            // If the item has been discussed, then strike through it.
            if (recordActionItem.Discussed)
            {
                runProperties.Append(strike);
            }

            // It the item is for this meeting, make it bold.
            if (recordActionItem.IsInitialRaising)
            {
                runProperties.Append(bold);
            }

            // If links are required, then add colour.
            if (_withLinks)
            {
                runProperties.Append(colour);
            }

            // Add text.
            var text = new Text($"{recordActionItem.Meeting.Group.Name} Action Item {recordActionItem.FormattedNumber}");
            runProperties.Append(text);

            run.Append(runProperties);

            // Setup paragraph.
            var noteTheStatusOf = new Run(new Text("Note the status of ") { Space = SpaceProcessingModeValues.Preserve });

            // Add inner details to paragraph with/without link as required.
            if (_withLinks)
            {
                var fileLocationRelativeToDocument = string.Format(
                    @"../../{0}/{1}",
                    MeetingZipDirectoryStructure.AgendaDirectory_ActionItemList,
                    NumberOrdinal.Ordinal(recordActionItem.Meeting.Number) + " " + recordActionItem.Meeting.Group.Name +
                    " " + "Meeting Action Item Status List.docx");

                var fileUri = new Uri(
                    string.Format("{0}#{1}", fileLocationRelativeToDocument, recordActionItem.Id),
                    UriKind.RelativeOrAbsolute);

                var hyperLinkRelationship = _wordDocument.AddHyperLinkRelationshipToDocument(
                    fileUri,
                    true,
                    "ai" + recordActionItem.Id.ToString());

                var actionLink = new Hyperlink(run)
                {
                    Id = hyperLinkRelationship.Id
                };

                returnValue = new Paragraph(noteTheStatusOf, actionLink);
            }
            else
            {
                returnValue = new Paragraph(noteTheStatusOf, run);
            }

            returnValue.ParagraphProperties = new ParagraphProperties();
            returnValue.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId
            {
                Val = AgendaDocumentStyleInformation.AgendaReferenceStyleId
            };

            return returnValue;
        }
    }
}
