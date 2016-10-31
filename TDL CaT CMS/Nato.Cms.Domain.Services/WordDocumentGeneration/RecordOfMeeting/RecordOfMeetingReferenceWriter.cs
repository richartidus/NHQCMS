using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Archiving;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeeting
{
    /// <summary>
    /// Writer for <see cref="RecordReference"/>s.
    /// </summary>
    internal class RecordOfMeetingReferenceWriter : IDocumentContentWriter<RecordReference>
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
        /// Initializes a new instance of the <see cref="RecordOfMeetingReferenceWriter"/> class.
        /// </summary>
        /// <param name="document">The document to populate.</param>
        /// <param name="withHyperlink">Whether to include hyperlink.</param>
        public RecordOfMeetingReferenceWriter(WordprocessingDocumentFacade document, bool withHyperlink = false)
        {
            _document = document;
            _withHyperlink = withHyperlink;
        }

        /// <summary>
        /// Generate the <see cref="RecordReference"/> paragraphs.
        /// </summary>
        /// <param name="reportReference">The <see cref="RecordReference"/> to use.</param>
        /// <returns>The <see cref="RecordReference"/> paragraphs.</returns>
        public List<Paragraph> WriteParagraph(RecordReference reportReference)
        {
            var referenceParagraphs = new List<Paragraph>();

            // Add the reference paragraph.
            referenceParagraphs.Add(CreateParagraph(reportReference));

            // Are there any comments for the agenda item?
            if (string.IsNullOrEmpty(reportReference.Comments) == false)
            {
                // Add the default comment title.
                referenceParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreate($"The {reportReference.RecordAgendaItem.Report_Section_Header.Report.Meeting.Group.Name}:"));

                // Split each comment paragraph, as these are numbered individually.
                var commentParagraphs = reportReference.Comments.Split(new[] { "\n" }, StringSplitOptions.None);
                foreach (var paragraph in commentParagraphs)
                {
                    // Add each comment paragaph, if its not empty.
                    if (string.IsNullOrWhiteSpace(paragraph) == false)
                    {
                        referenceParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(paragraph, StandardDocumentStyleInformation.CommentStyleId));
                    }
                }
            }

            return referenceParagraphs;
        }

        /// <summary>
        /// Generate the <see cref="RecordReference"/> paragraphs.
        /// </summary>
        /// <param name="reportReference">The <see cref="RecordReference"/> to use.</param>
        /// <returns>The <see cref="RecordReference"/> paragraphs.</returns>
        private Paragraph CreateParagraph(RecordReference reportReference)
        {
            var referenceParagraph = default(Paragraph);

            // Bold if this is a new reference.
            var referenceStyleId = StandardDocumentStyleInformation.ReferenceStyleId;
            if (reportReference.IsInitialRaising)
            {
                referenceStyleId = StandardDocumentStyleInformation.ReferenceBoldStyleId;

                // Bold and Striked-through if reference is not to be carried over as well.
                if (reportReference.State == AgendaItemElementState.Closed)
                {
                    referenceStyleId = StandardDocumentStyleInformation.ReferenceBoldStrikedThroughStyleId;
                }
            }

            // Striked-through if reference is not to be carried over.
            else if (reportReference.State == AgendaItemElementState.Closed)
            {
                referenceStyleId = StandardDocumentStyleInformation.ReferenceStrikedThroughStyleId;
            }

            // Create the default paragraph.
            referenceParagraph = WordprocessingMLHelper.QuickParagraphCreate(reportReference.Revision.DocumentNumberForRevision);

            // Should we include hyperlink?
            if (_withHyperlink)
            {
                // Generate hyperlink if published file is available.
                if (reportReference.Revision.PublishedFile != null)
                {
                    var referenceFolder = $@"{MeetingZipDirectoryStructure.ReferenceDirectory}\{reportReference.RecordAgendaItem.Report_Section_Header.Position}_{reportReference.RecordAgendaItem.Position} {reportReference.RecordAgendaItem.Name}";

                    var fileLocationRelativeToDocument = $@"../../{referenceFolder}/{reportReference.Revision.PublishedFile.FullFileName}";
                    var fileUri = new Uri($"{fileLocationRelativeToDocument}#{reportReference.Id}", UriKind.RelativeOrAbsolute);
                    var fileHyperlink = _document.AddHyperLinkRelationshipToDocument(fileUri, true, $"rs{reportReference.Id.ToString()}");

                    // Update paragraph with hyperlink.
                    referenceParagraph = new Paragraph(new Hyperlink(new Run(new Text(reportReference.Revision.DocumentNumberForRevision)))
                    {
                        Id = fileHyperlink.Id
                    });
                }
            }

            // Set the reference style.
            referenceParagraph.ParagraphProperties = new ParagraphProperties
            {
                ParagraphStyleId = new ParagraphStyleId { Val = referenceStyleId }
            };

            return referenceParagraph;
        }
    }
}
