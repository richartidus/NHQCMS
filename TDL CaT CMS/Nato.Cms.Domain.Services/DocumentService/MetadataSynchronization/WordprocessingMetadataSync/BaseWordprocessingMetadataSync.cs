using System;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync
{
    /// <summary>
    /// Updates metadata between the CMS data store and an OpenXML <see cref="WordprocessingDocument"/>.
    /// </summary>
    /// <typeparam name="TMetadataHandler">The type of metadata handler for the OpenXML document.</typeparam>
    internal abstract class BaseWordprocessingMetadataSync<TMetadataHandler> : BaseMetadataSync<TMetadataHandler, WordprocessingDocument>
        where TMetadataHandler : OpenXmlPackageMetadataHandler<WordprocessingDocument>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseWordprocessingMetadataSync{TMetadataHandler}"/> class.
        /// </summary>
        /// <param name="revision">The CMS <see cref="Revision"/> model to be updated.</param>
        /// <param name="openXmlMetadataHandler">The handler to use when updating the OpenXML document.</param>
        protected BaseWordprocessingMetadataSync(Revision revision, TMetadataHandler openXmlMetadataHandler)
            : base(revision, openXmlMetadataHandler)
        {
        }

        /// <summary>
        /// Updates metadata between a OpenXML document and the CMS metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS properties.</param>
        /// <exception cref="MetadataSyncException">Thrown if the sync fails.</exception>
        public override void Sync(bool prioritizeCms = false)
        {
            try
            {
                var associatedDocument = Revision.Document;
                var assignedClassification = Revision.Classification;

                SyncMetadataProperty(
                    associatedDocument,
                    document => document.Title,
                    openXml => openXml.Title,
                    GetMetadataSourcePriority(MetadataSourcePriority.PrioritiseDocumentProperty, prioritizeCms));

                SyncMetadataProperty(
                    assignedClassification,
                    classification => classification.Name,
                    openXml => openXml.Classification,
                    GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

                SetMetadataProperty(
                    Revision.ApprovedDate ?? DateTime.UtcNow,
                    OpenXmlMetadataHandler,
                    openXml => openXml.DocumentDate);

                SetMetadataProperty(
                    GetReleasability(),
                    OpenXmlMetadataHandler,
                    openXml => openXml.Releasability);

                SyncAdditionalMetadata();

                OpenXmlMetadataHandler.CommitChanges();
            }
            catch (Exception exception)
            {
                throw new MetadataSyncException(exception);
            }
        }

        /// <summary>
        /// Sets the value of a content control in a document. Also removes any placeholders from the control.
        /// </summary>
        /// <param name="document">The document containing the content control to change.</param>
        /// <param name="controlTag">The Tag property of the content control to change.</param>
        /// <param name="newContent">The new SdtContentBlock to use for the content control.</param>
        protected static void SetContentControlBlockValue(
            WordprocessingDocument document,
            string controlTag,
            SdtContentBlock newContent)
        {
            var sdtBlocks = document.MainDocumentPart.Document.Descendants<SdtBlock>();
            var controlBlock = sdtBlocks.FirstOrDefault(
                block => block.SdtProperties.GetFirstChild<Tag>().Val.Value == controlTag);
            if (controlBlock != null)
            {
                controlBlock.SdtContentBlock = newContent;
                RemovePlaceholders(controlBlock);
            }
        }

        /// <summary>
        /// Sets the value of a content control in a document. Also removes any placeholders from the control.
        /// </summary>
        /// <param name="document">The document containing the content control to change.</param>
        /// <param name="controlTag">The Tag property of the content control to change.</param>
        /// <param name="newContent">The new SdtContentRun to use for the content control.</param>
        protected static void SetContentControlRunValue(
            WordprocessingDocument document,
            string controlTag,
            SdtContentRun newContent)
        {
            var sdtRuns = document.MainDocumentPart.Document.Descendants<SdtRun>();
            var controlRun = sdtRuns.FirstOrDefault(
                run => run.SdtProperties.GetFirstChild<Tag>().Val.Value == controlTag);
            if (controlRun != null)
            {
                controlRun.SdtContentRun = newContent;
                RemovePlaceholders(controlRun);
            }
        }

        /// <summary>
        /// Updates additional metadata on top of the base class's metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS.</param>
        protected abstract void SyncAdditionalMetadata(bool prioritizeCms = false);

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
    }
}
