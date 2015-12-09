using System;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers
{
    /// <summary>
    /// Base SharePoint mapper for content types that inherit the Document Revision content type.
    /// </summary>
    /// <typeparam name="TDocumentContentType">The type of content type inheriting from DocumentRevision.</typeparam>
    public abstract class BaseDgwmDocumentMetadataMapper<TDocumentContentType> : ISharePointMetadataMapper
        where TDocumentContentType : DgwmRevisionContentType
    {
        /// <summary>
        /// The string used by string.Format when formatting the releasability name.
        /// </summary>
        private const string RELEASABILITY_FORMAT_STRING = "Releasable to {0}";

        /// <summary>
        /// The instance of the content type to update the metadata of.
        /// </summary>
        protected TDocumentContentType ContentTypeInstance { get; private set; }

        /// <summary>
        /// Creates a mapper for a DocumentRevision document type.
        /// </summary>
        /// <param name="contentTypeInstance">The instance of a content type to update.</param>
        protected BaseDgwmDocumentMetadataMapper(TDocumentContentType contentTypeInstance)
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
            ContentTypeInstance.DocumentDate = revision.ApprovedDate ?? DateTime.UtcNow;
            ContentTypeInstance.Title = revision.Document.Title;

            if (!ReleasabilityIsNone(revision))
            {
                ContentTypeInstance.Releasability = string.Format(RELEASABILITY_FORMAT_STRING, revision.Releasability.DisplayName);
            }
        }

        /// <summary>
        /// Updates metadata that is not included in the base mapper.
        /// </summary>
        /// <param name="revision">The CMS revision object to get data from.</param>
        protected abstract void UpdateAdditionalMetadata(Revision revision);

        /// <summary>
        /// Checks if a revisions releasability is the "None" releasability.
        /// </summary>
        /// <param name="revision">The revision to check the releasability of.</param>
        /// <returns>True if the releasability is None, false otherwise.</returns>
        private static bool ReleasabilityIsNone(Revision revision)
        {
            return string.Equals(revision.Releasability.DisplayName, Releasability.NONE_RELEASABILITY_NAME,
                StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Gets the text to display for the Silence Procedure in the document.
        /// </summary>
        /// <param name="imsDocument">Document to get the silence procedure of.</param>
        /// <returns>Text to display in document.</returns>
        protected string GetSilenceProcedure(ImsDocument imsDocument)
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
