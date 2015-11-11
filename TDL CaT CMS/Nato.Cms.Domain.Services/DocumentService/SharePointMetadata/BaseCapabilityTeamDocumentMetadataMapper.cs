using System;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadata
{
    /// <summary>
    /// Base SharePonit mapper for content types that inherit the Document Revision content type.
    /// </summary>
    /// <typeparam name="TDocumentContentType">The type of content type inheriting from DocumentRevision.</typeparam>
    abstract class BaseCapabilityTeamDocumentMetadataMapper<TDocumentContentType> : ISharePointMetadataMapper
        where TDocumentContentType : DocumentRevisionContentType
    {
        /// <summary>
        /// The instance of the content type to update the metadata of.
        /// </summary>
        protected TDocumentContentType ContentTypeInstance { get; private set; }

        /// <summary>
        /// Creates a mapper for a DocumentRevision document type.
        /// </summary>
        /// <param name="contentTypeInstance">The instance of a content type to update.</param>
        protected BaseCapabilityTeamDocumentMetadataMapper(TDocumentContentType contentTypeInstance)
        {
            ContentTypeInstance = contentTypeInstance;
        }

        /// <summary>
        /// Updates the metadata of the content type instance this mapper is for.
        /// </summary>
        /// <param name="revision">Revision to get data from.</param>
        public void UpdateMetadata(Revision revision)
        {
            UpdateBaseMetadata(revision);
            UpdateAdditionalMetadata(revision);

            ContentTypeInstance.CommitChanges();
        }

        /// <summary>
        /// Updates common metadata that all DocumentRevision content types have.
        /// </summary>
        /// <param name="revision">Revision to get data from.</param>
        private void UpdateBaseMetadata(Revision revision)
        {
            ContentTypeInstance.Classification = revision.Classification.Name;
            if (!string.Equals(revision.Releasability.DisplayName, Releasability.NONE_RELEASABILITY_NAME, StringComparison.OrdinalIgnoreCase))
            {
                ContentTypeInstance.Releasability = string.Format("Releasable to {0}", revision.Releasability.DisplayName);
            }
            ContentTypeInstance.DocumentDate = DateTime.Now;
            ContentTypeInstance.DocumentNumber = revision.DocumentNumberForRevision;
            ContentTypeInstance.Meeting = revision.Meeting.Number;
            ContentTypeInstance.Revision = revision.RevisionNumber;
            ContentTypeInstance.Originator = revision.Document.Originator.Abbreviation;
            ContentTypeInstance.Group = revision.Meeting.Group.DocumentPrefix;
            ContentTypeInstance.Title = revision.Document.Title;
        }

        /// <summary>
        /// Updates metadata that is not included in the base mapper.
        /// </summary>
        /// <param name="revision">The CMS revision object to get data from.</param>
        protected abstract void UpdateAdditionalMetadata(Revision revision);
    }
}
