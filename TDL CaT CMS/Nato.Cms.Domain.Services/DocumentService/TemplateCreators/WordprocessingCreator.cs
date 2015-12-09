using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Creates new Documents from a template within SharePoint.
    /// </summary>
    public class WordprocessingCreator : TemplateCreatorBase
    {
        protected readonly Revision m_unpublishedRevision;

        /// <summary>
        /// Gets a stream containing a generated document as a Word document file.
        /// </summary>
        /// <returns>Stream containing generated Word document file.</returns>
        public override Stream GenerateStream()
        {
            var templateStream = GetTemplate();

            using (var wordprocessingDocument = WordprocessingDocument.Open(templateStream, true))
            {
                var metadataSyncFactory = new WordprocessingMetadataSyncFactory(m_unpublishedRevision, wordprocessingDocument);
                var metadataSync = metadataSyncFactory.GetMetadataSyncForDocumentType();
                metadataSync.Sync();

                wordprocessingDocument.ChangeDocumentType(WordprocessingDocumentType.Document);
                wordprocessingDocument.MainDocumentPart.Document.Save();
                wordprocessingDocument.Close();
            }

            templateStream.Position = 0;
            return templateStream;
        }

        /// <summary>
        /// Sets the value of a content control in a document. Also removes any placeholders from the control.
        /// </summary>
        /// <param name="document">The document containing the content control to change.</param>
        /// <param name="controlTag">The Tag property of the content control to change.</param>
        /// <param name="newContent">The new SdtContentBlock to use for the content control.</param>
        protected static void SetContentControlBlockValue(WordprocessingDocument document, string controlTag, SdtContentBlock newContent)
        {
            var sdtBlocks = document.MainDocumentPart.Document.Descendants<SdtBlock>();
            var controlBlock = sdtBlocks.First(block => block.SdtProperties.GetFirstChild<Tag>().Val.Value == controlTag);

            controlBlock.SdtContentBlock = newContent;
            RemovePlaceholders(controlBlock);
        }

        /// <summary>
        /// Sets the value of a content control in a document. Also removes any placeholders from the control.
        /// </summary>
        /// <param name="document">The document containing the content control to change.</param>
        /// <param name="controlTag">The Tag property of the content control to change.</param>
        /// <param name="newContent">The new SdtContentRun to use for the content control.</param>
        protected static void SetContentControlRunValue(WordprocessingDocument document, string controlTag, SdtContentRun newContent)
        {
            var sdtRuns = document.MainDocumentPart.Document.Descendants<SdtRun>();
            var controlRun = sdtRuns.First(run => run.SdtProperties.GetFirstChild<Tag>().Val.Value == controlTag);

            controlRun.SdtContentRun = newContent;
            RemovePlaceholders(controlRun);
        }

        /// <summary>
        /// Removes any ShowingPlaceholder elements from the passed element or it's descendants.
        /// </summary>
        /// <param name="element">The element to remove w:showingPlcHdr tags from.</param>
        private static void RemovePlaceholders(OpenXmlElement element)
        {
            var placeholderElements = element.Descendants<ShowingPlaceholder>();
            foreach (var placeholderElement in placeholderElements)
            {
                placeholderElement.Remove();
            }
        }

        /// <summary>
        /// Get a new Document factory.
        /// </summary>
        /// <param name="sharePointContext">The SharePoint context to use in SharePoint operations.</param>
        /// <param name="sharePointContentTypeId">The Content Type of the document within SharePoint.</param>
        public WordprocessingCreator(ClientContext sharePointContext, string sharePointContentTypeId, Revision unpublishedRevision)
            : base(sharePointContext, sharePointContentTypeId)
        {
            m_unpublishedRevision = unpublishedRevision;
        }
    }
}
