using System;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync
{
    /// <summary>
    /// Updates metadata between the CMS data store and an OpenXML <see cref="WordprocessingDocument"/>.
    /// </summary>
    /// <typeparam name="TMetadataHandler">The type of metadata handler for the OpenXML document.</typeparam>
    internal abstract class BaseWordprocessingMetadataSync<TMetadataHandler> : BaseMetadataSync<TMetadataHandler>
        where TMetadataHandler : OpenXmlPackageMetadataHandler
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
        /// Updates additional metadata on top of the base class's metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS.</param>
        protected abstract void SyncAdditionalMetadata(bool prioritizeCms = false);
    }
}
