using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers
{
    /// <summary>
    /// SharePoint mapper for the <see cref="ImstamDocumentContentType"/>.
    /// </summary>
    public class ImstamDocumentMetadataMapper : BaseDgwmDocumentMetadataMapper<ImstamDocumentContentType>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImstamDocumentMetadataMapper"/> class.
        /// </summary>
        /// <param name="revision">Revision to get data from.</param>
        /// <param name="sharePointFile">The File within SharePoint that uses the content type.</param>
        public ImstamDocumentMetadataMapper(Revision revision, File sharePointFile)
            : base(revision, new ImstamDocumentContentType(sharePointFile))
        {
        }

        /// <summary>
        /// Updates metadata that is not included in the base mapper.
        /// </summary>
        protected override void UpdateAdditionalMetadata()
        {
            var imstamDocument = Revision.Document as ImstamDocument;

            if (imstamDocument == null)
            {
                throw new NullReferenceException(
                    "Document associated with the revision could not be cast to an Ac322Document type.");
            }

            ContentTypeInstance.DocumentNumber = imstamDocument.DocumentNumber;
            ContentTypeInstance.ActionOfficerName = imstamDocument.FormattedActionOfficers();
            ContentTypeInstance.Addressee = imstamDocument.Addressee;
            ContentTypeInstance.DocumentReferences = "Insert references here...";
            ContentTypeInstance.SignatureBlock = "Insert signature here...";
            ContentTypeInstance.DocumentEnclosures = "Insert enclosures here...";
            ContentTypeInstance.DocumentAnnexes = "Insert annexes here...";
            ContentTypeInstance.CopyTo = "Insert copy to here...";
        }
    }
}
