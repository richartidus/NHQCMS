using System;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.CapabilityTeamDocumentMappers
{
    /// <summary>
    /// Base SharePoint mapper for content types that inherit the Document Revision content type.
    /// </summary>
    /// <typeparam name="TDocumentContentType">The type of content type inheriting from DocumentRevision.</typeparam>
    internal abstract class BaseCapabilityTeamDocumentMetadataMapper<TDocumentContentType> : IMetadataSync
        where TDocumentContentType : DocumentRevisionContentType
    {
        /// <summary>
        /// The string used by string.Format when formatting the releasability name.
        /// </summary>
        private const string RELEASABILITY_FORMAT_STRING = "Releasable to {0}";

        protected readonly Revision Revision;

        /// <summary>
        /// Creates a mapper for a DocumentRevision document type.
        /// </summary>
        /// <param name="revision">Revision to get data from.</param>
        /// <param name="contentTypeInstance">The instance of a content type to update.</param>
        protected BaseCapabilityTeamDocumentMetadataMapper(Revision revision, TDocumentContentType contentTypeInstance)
        {
            Revision = revision;
            ContentTypeInstance = contentTypeInstance;
        }

        /// <summary>
        /// The instance of the content type to update the metadata of.
        /// </summary>
        protected TDocumentContentType ContentTypeInstance { get; private set; }

        /// <summary>
        /// Updates the metadata of the content type instance this mapper is for.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS.</param>
        public void Sync(bool prioritizeCms = false)
        {
            UpdateBaseMetadata(Revision);
            UpdateAdditionalMetadata();

            ContentTypeInstance.CommitChanges();
        }

        /// <summary>
        /// Updates common metadata that all DocumentRevision content types have.
        /// </summary>
        /// <param name="revision">Revision to get data from.</param>
        private void UpdateBaseMetadata(Revision revision)
        {
            ContentTypeInstance.Classification = revision.Classification.Name;
            ContentTypeInstance.DocumentDate = revision.ApprovedDate ?? DateTime.UtcNow;
            ContentTypeInstance.DocumentNumber = revision.DocumentNumberForRevision;
            ContentTypeInstance.Meeting = revision.Meeting.Number;
            ContentTypeInstance.Revision = revision.RevisionNumber;
            ContentTypeInstance.Originator = revision.Document.Originator.Abbreviation;
            ContentTypeInstance.Group = revision.Meeting.Group.DocumentPrefix;
            ContentTypeInstance.Title = revision.Document.Title;

            if (!ReleasabilityIsNone(revision))
            {
                ContentTypeInstance.Releasability = string.Format(
                    RELEASABILITY_FORMAT_STRING,
                    revision.Releasability.DisplayName);
            }
        }

        /// <summary>
        /// Updates metadata that is not included in the base mapper.
        /// </summary>
        protected abstract void UpdateAdditionalMetadata();

        /// <summary>
        /// Checks if a revisions releasability is the "None" releasability.
        /// </summary>
        /// <param name="revision">The revision to check the releasability of.</param>
        /// <returns>True if the releasability is None, false otherwise.</returns>
        private static bool ReleasabilityIsNone(Revision revision)
        {
            return string.Equals(
                revision.Releasability.DisplayName,
                Releasability.NoneReleasabilityName,
                StringComparison.OrdinalIgnoreCase);
        }
    }
}
