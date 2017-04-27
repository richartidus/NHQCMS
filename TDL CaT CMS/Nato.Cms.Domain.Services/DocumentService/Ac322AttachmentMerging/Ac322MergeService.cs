using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;

namespace Nato.Cms.Domain.Services.DocumentService.Ac322AttachmentMerging
{
    /// <summary>
    /// Service to merge <see cref="Ac322DocumentAttachment"/>s to their associated <see cref="Ac322Document"/>.
    /// </summary>
    public class Ac322MergeService
    {
        /// <summary>
        /// Service to use when working with <see cref="Revision"/>s.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// <see cref="User"/> performing the attachment merge.
        /// </summary>
        private readonly User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322MergeService"/> class.
        /// </summary>
        /// <param name="documentRevisionService">Service to use when working with <see cref="Revision"/>s.</param>
        /// <param name="user"><see cref="User"/> performing the attachment merge.</param>
        public Ac322MergeService(IDocumentRevisionService documentRevisionService, User user)
        {
            _documentRevisionService = documentRevisionService;
            _user = user;
        }

        /// <summary>
        /// Creates a stream for an <see cref="Ac322Document"/> containing the document itself, along with the content
        /// of associated <see cref="Ac322DocumentAttachment"/>s.
        /// </summary>
        /// <param name="ac322Document">Document to merge attachments of.</param>
        /// <returns>Stream containing whole <see cref="WordprocessingDocument"/>.</returns>
        public Stream CreateMergedDocument(Ac322Document ac322Document)
        {
            if (ac322Document == null)
            {
                throw new ArgumentNullException(nameof(ac322Document));
            }

            var attachmentStreams = new List<Stream>();

            foreach (var annexAttachment in ac322Document.Annexes)
            {
                attachmentStreams.Add(PrepareAttachment(annexAttachment));
            }

            foreach (var enclosureAttachment in ac322Document.Enclosures)
            {
                attachmentStreams.Add(PrepareAttachment(enclosureAttachment));
            }

            var ac322DraftStream = DownloadAc322DraftToMemory(ac322Document);
            var ac322WordprocessingDocument = WordprocessingDocument.Open(ac322DraftStream, true);

            // If there are any attachments, move the final section properties to be a child of the current final
            // paragraph, so the properties apply to the end of the AC/322 document instead of the last attachment.
            if (attachmentStreams.Any())
            {
                ac322WordprocessingDocument
                    .MainDocumentPart
                    .Document
                    .Body
                    .MoveDocumentFinalSectionPropertiesToChildOfLastParagraph();
            }

            OpenXmlElement elementToInsertAfter = ac322WordprocessingDocument.MainDocumentPart.Document.Body.Elements<Paragraph>().Last();
            foreach (var attachmentStream in attachmentStreams)
            {
                var sectionPageBreakParagraph = new Paragraph(
                new ParagraphProperties(
                    new SectionProperties(
                        new SectionType { Val = SectionMarkValues.NextPage },
                        new PageNumberType { Start = 1 })));

                elementToInsertAfter.InsertAfterSelf(sectionPageBreakParagraph);

                var attachmentAltChunkId = CreateAlternativeFormatImportPart(ac322WordprocessingDocument, attachmentStream);

                var altChunk = new AltChunk(new AltChunkProperties { MatchSource = new MatchSource { Val = false } });
                altChunk.Id = attachmentAltChunkId;
                sectionPageBreakParagraph.InsertAfterSelf(altChunk);

                elementToInsertAfter = altChunk;
            }

            ac322WordprocessingDocument.Close();
            return ac322DraftStream;
        }

        /// <summary>
        /// Creates an <see cref="AlternativeFormatImportPart"/> and adds it to a document.
        /// </summary>
        /// <param name="document">Document to add the part and data to.</param>
        /// <param name="chunkData">Data to add to the part.</param>
        /// <returns>ID of the part the data was fed to.</returns>
        private string CreateAlternativeFormatImportPart(WordprocessingDocument document, Stream chunkData)
        {
            var altChunkId = $"altPart_{Guid.NewGuid().ToString()}";

            var chunkPart = document.MainDocumentPart.AddAlternativeFormatImportPart(
                AlternativeFormatImportPartType.WordprocessingML,
                altChunkId);

            chunkData.Position = 0;
            chunkPart.FeedData(chunkData);

            return altChunkId;
        }

        /// <summary>
        /// Adds a section break that starts on the next page to the end of a document.
        /// </summary>
        /// <param name="document">Document to add section break to.</param>
        private Paragraph AppendSectionPageBreak(DocumentFormat.OpenXml.Wordprocessing.Document document)
        {
            var sectionPageBreakParagraph = new Paragraph(
                new ParagraphProperties(
                    new SectionProperties(
                        new SectionType { Val = SectionMarkValues.NextPage })));

            document.Body.Elements<Paragraph>().Last().InsertAfterSelf(sectionPageBreakParagraph);

            return sectionPageBreakParagraph;
        }

        /// <summary>
        /// Gets an attachment from SharePoint and prepares the document to be attached to another document.
        /// </summary>
        /// <param name="attachment">Attachment to download and prepare.</param>
        /// <returns>Stream of prepared attachment.</returns>
        private Stream PrepareAttachment(Ac322DocumentAttachment attachment)
        {
            var attachmentStream = DownloadRevisionToMemory(attachment.AttachedRevision);

            var openXmlContentConverter = new OpenXmlContentConverter();
            var preparedStream = openXmlContentConverter.ConvertToAltChunkStream(attachmentStream);

            return preparedStream;
        }

        /// <summary>
        /// Copies a AC/322 draft <see cref="Stream"/> from SharePoint to a local <see cref="MemoryStream"/>.
        /// </summary>
        /// <param name="ac322Document">Document to download draft stream of.</param>
        /// <returns>Stream containing draft file.</returns>
        /// <remarks>Stream has to be copied to local memory stream so it can be edited.</remarks>
        private MemoryStream DownloadAc322DraftToMemory(Ac322Document ac322Document)
        {
            var localFileStream = new MemoryStream();

            using (var sharePointFileStream = _documentRevisionService.DraftFileStream(
                ac322Document.Draft,
                _user))
            {
                sharePointFileStream.CopyTo(localFileStream);
            }

            return localFileStream;
        }

        /// <summary>
        /// Copies a published <see cref="Stream"/> from SharePoint to a local <see cref="MemoryStream"/>.
        /// </summary>
        /// <param name="revision">Revision to download published stream of.</param>
        /// <returns>Stream containing published file.</returns>
        /// <remarks>Stream has to be copied to local memory stream so it can be edited.</remarks>
        private MemoryStream DownloadRevisionToMemory(Revision revision)
        {
            var localFileStream = new MemoryStream();

            using (var sharePointFileStream = _documentRevisionService.PublishedFileStream(
                revision,
                revision.PublishedOriginalFile,
                _user))
            {
                sharePointFileStream.CopyTo(localFileStream);
            }

            return localFileStream;
        }
    }
}
