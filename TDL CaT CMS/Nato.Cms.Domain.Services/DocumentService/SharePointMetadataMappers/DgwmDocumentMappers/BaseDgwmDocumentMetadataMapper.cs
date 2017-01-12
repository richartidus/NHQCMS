using System;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers
{
    /// <summary>
    /// Base SharePoint mapper for content types that inherit the Document Revision content type.
    /// </summary>
    /// <typeparam name="TDocumentContentType">The type of content type inheriting from DocumentRevision.</typeparam>
    public abstract class BaseDgwmDocumentMetadataMapper<TDocumentContentType> : IMetadataSync
        where TDocumentContentType : DgwmRevisionContentType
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
        protected BaseDgwmDocumentMetadataMapper(Revision revision, TDocumentContentType contentTypeInstance)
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
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS properties.</param>
        public void Sync(bool prioritizeCms = false)
        {
            UpdateBaseMetadata();
            UpdateAdditionalMetadata();

            ContentTypeInstance.CommitChanges();
        }

        /// <summary>
        /// Updates common metadata that all DocumentRevision content types have.
        /// </summary>
        private void UpdateBaseMetadata()
        {
            ContentTypeInstance.Classification = Revision.Classification.Name;
            ContentTypeInstance.DocumentDate = Revision.ApprovedDate ?? DateTime.UtcNow;
            ContentTypeInstance.Title = Revision.Document.Title;

            if (!ReleasabilityIsNone(Revision))
            {
                ContentTypeInstance.Releasability = string.Format(
                    RELEASABILITY_FORMAT_STRING,
                    Revision.Releasability.DisplayName);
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

        /// <summary>
        /// Gets the text to display for the Silence Procedure in the document.
        /// </summary>
        /// <param name="imsDocument">Document to get the silence procedure of.</param>
        /// <returns>Text to display in document.</returns>
        protected static string GetSilenceProcedure(ImsDocument imsDocument)
        {
            var silenceProcedureText = "Insert silence procedure here...";

            if (imsDocument.EndOfCommentOrSilence != null)
            {
                silenceProcedureText = imsDocument.EndOfCommentOrSilence.ToString();
            }

            return silenceProcedureText;
        }
    }
}
