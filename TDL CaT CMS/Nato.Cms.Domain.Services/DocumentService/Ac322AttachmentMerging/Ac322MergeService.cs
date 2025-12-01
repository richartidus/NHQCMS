using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using OpenXmlPowerTools;
using System;
using System.Collections.Generic;
using System.IO;

namespace Nato.Cms.Domain.Services.DocumentService.Ac322AttachmentMerging
{
    /// <summary>
    /// Service to merge <see cref="Ac322DocumentAttachment"/>s to their associated <see cref="Ac322Document"/>.
    /// </summary>
    public class Ac322MergeService
    {
        /// <summary>
        /// Number to start counting attachment positions at.
        /// </summary>
        /// <remarks>This value is prefixed to page numbers on attachments.</remarks>
        private const uint InitialAttachmentPosition = 1;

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

            // Create a list of attachment streams the be merged with the AC/322 document.
            var attachmentStreams = new List<MemoryStream>();
            var attachmentPosition = InitialAttachmentPosition;

            foreach (var annexAttachment in ac322Document.Annexes)
            {
                // Check the file type, as we can only merge docx.
                var publishedFile = annexAttachment.AttachedRevision.PublishedOriginalFile ?? annexAttachment.AttachedRevision.PublishedFile;
                if (publishedFile != null && publishedFile.Type.Extension == "docx")
                {
                    attachmentStreams.Add(PrepareAttachment(annexAttachment, attachmentPosition));
                    attachmentPosition++;
                }
            }

            foreach (var enclosureAttachment in ac322Document.Enclosures)
            {
                // Check the file type, as we can only merge docx.
                var publishedFile = enclosureAttachment.AttachedRevision.PublishedOriginalFile ?? enclosureAttachment.AttachedRevision.PublishedFile;
                if (publishedFile != null && publishedFile.Type.Extension == "docx")
                {
                    attachmentStreams.Add(PrepareAttachment(enclosureAttachment, attachmentPosition));
                    attachmentPosition++;
                }
            }

            // Create list of documents to be merged together.
            var documentsToMerge = new List<Source>();

            // Add the base AC/322 document to the merge list.
            var ac322DraftStream = DownloadAc322DraftToMemory(ac322Document);
            documentsToMerge.Add(new Source(new WmlDocument(ac322DraftStream.Length.ToString(), ac322DraftStream), true));

            // Add each attachment to the merge list.
            foreach (var attachmentStream in attachmentStreams)
            {
                documentsToMerge.Add(new Source(new WmlDocument(attachmentStream.Length.ToString(), attachmentStream), true));
            }

            // Merge the documents together.
            var mergedDocument = DocumentBuilder.BuildDocument(documentsToMerge);

            // Put the merged document into a stream so it can be sent to the client.
            var memoryStream = new MemoryStream();
            mergedDocument.WriteByteArray(memoryStream);

            return memoryStream;
        }

        /// <summary>
        /// Gets an attachment from SharePoint and prepares the document to be attached to another document.
        /// </summary>
        /// <typeparam name="TAc322DocumentAttachment">Type of document attachment.</typeparam>
        /// <param name="attachment">Attachment to download and prepare.</param>
        /// <param name="position">Position of the attachment within the document.</param>
        /// <returns>Stream of prepared attachment.</returns>
        private MemoryStream PrepareAttachment<TAc322DocumentAttachment>
            (TAc322DocumentAttachment attachment, uint position)
            where TAc322DocumentAttachment : Ac322DocumentAttachment
        {
            var attachmentStream = DownloadRevisionToMemory(attachment.AttachedRevision);

            var preparer = new WordprocessingDocumentAttachmentPreparer<TAc322DocumentAttachment>();
            var preparedStream = preparer.Prepare(attachmentStream, attachment, position);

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

            //using (var sharePointFileStream = _documentRevisionService.PublishedFileStream(
            //    revision,
            //    revision.PublishedOriginalFile ?? revision.PublishedFile,
            //    _user))
            //{
            //    sharePointFileStream.CopyTo(localFileStream);
            //}

            return localFileStream;
        }
    }
}
