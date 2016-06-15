using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers
{
    /// <summary>
    /// SharePoint mapper for the <see cref="ImsmDocumentContentType"/>.
    /// </summary>
    public class ImsmDocumentMetadataMapper : BaseDgwmDocumentMetadataMapper<ImsmDocumentContentType>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImsmDocumentMetadataMapper"/> class.
        /// </summary>
        /// <param name="revision">Revision to get data from.</param>
        /// <param name="sharePointFile">The File within SharePoint that uses the content type.</param>
        public ImsmDocumentMetadataMapper(Revision revision, File sharePointFile)
            : base(revision, new ImsmDocumentContentType(sharePointFile))
        {
        }

        /// <summary>
        /// Updates metadata that is not included in the base mapper.
        /// </summary>
        protected override void UpdateAdditionalMetadata()
        {
            var imswmDocument = Revision.Document as ImsmDocument;

            if (imswmDocument == null)
            {
                throw new NullReferenceException(
                    "Document associated with the revision could not be cast to an ImsmDocument type.");
            }

            ContentTypeInstance.DocumentNumber = imswmDocument.DocumentNumber;
            ContentTypeInstance.ActionOfficerName = imswmDocument.FormattedActionOfficers();
            ContentTypeInstance.Addressee = string.IsNullOrWhiteSpace(imswmDocument.Addressee)
                ? "Insert addressee here..."
                : imswmDocument.Addressee;
            ContentTypeInstance.DocumentReferences = "Insert references here...";
            ContentTypeInstance.SignatureBlock = "Insert signature here...";
            ContentTypeInstance.DocumentEnclosures = "Insert enclosures here...";
            ContentTypeInstance.DocumentAnnexes = "Insert annexes here...";
            ContentTypeInstance.CopyTo = "Insert copy to here...";
        }
    }
}
