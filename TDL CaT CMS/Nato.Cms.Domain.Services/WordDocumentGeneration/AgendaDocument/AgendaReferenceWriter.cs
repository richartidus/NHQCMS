using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Archiving;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    /// <summary>
    /// Writer for <see cref="AgendaReference"/>s.
    /// </summary>
    internal class AgendaReferenceWriter : IDocumentContentWriter<AgendaReference>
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
        /// Initializes a new instance of the <see cref="AgendaReferenceWriter"/> class.
        /// </summary>
        /// <param name="document">The document to populate.</param>
        /// <param name="withHyperlink">Whether to include hyperlink.</param>
        public AgendaReferenceWriter(WordprocessingDocumentFacade document, bool withHyperlink = false)
        {
            _document = document;
            _withHyperlink = withHyperlink;
        }

        /// <summary>
        /// Generate the <see cref="AgendaReference"/> paragraphs.
        /// </summary>
        /// <param name="agendaReference">The <see cref="AgendaReference"/> to use.</param>
        /// <returns>The <see cref="RecordReference"/> paragraphs.</returns>
        public List<Paragraph> WriteParagraph(AgendaReference agendaReference)
        {
            var referenceParagraphs = new List<Paragraph>();

            // Bold if this is a new reference.
            var referenceStyleId = StandardDocumentStyleInformation.ReferenceStyleId;
            if (agendaReference.IsInitialRaising)
            {
                referenceStyleId = StandardDocumentStyleInformation.ReferenceBoldStyleId;
            }

            // Create the default paragraph.
            var referenceParagraph = WordprocessingMLHelper.QuickParagraphCreate(agendaReference.Revision.DocumentNumberForRevision);

            // Should we include hyperlink?
            if (_withHyperlink)
            {
                // Generate hyperlink if published file is available.
                if (agendaReference.Revision.PublishedFile != null)
                {
                    var referenceFolder = $@"{MeetingZipDirectoryStructure.ReferenceDirectory}\{agendaReference.AgendaAgendaItem.AgendaSectionHeader.Position}_{agendaReference.AgendaAgendaItem.Position} {agendaReference.AgendaAgendaItem.Name}";

                    var fileLocationRelativeToDocument = $@"../../{referenceFolder}/{agendaReference.Revision.PublishedFile.FullFileName}";
                    var fileUri = new Uri($"{fileLocationRelativeToDocument}#{agendaReference.Id}", UriKind.RelativeOrAbsolute);
                    var fileHyperlink = _document.AddHyperLinkRelationshipToDocument(fileUri, true, $"rs{agendaReference.Id.ToString()}");

                    // Update paragraph with hyperlink.
                    referenceParagraph = new Paragraph(new Hyperlink(new Run(new Text(agendaReference.Revision.DocumentNumberForRevision)))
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

            // Add the reference paragraoph.
            referenceParagraphs.Add(referenceParagraph);

            return referenceParagraphs;
        }
    }
}
