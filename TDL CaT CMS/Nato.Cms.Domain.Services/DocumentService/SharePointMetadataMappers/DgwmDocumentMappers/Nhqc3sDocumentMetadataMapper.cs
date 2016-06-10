using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers
{
    /// <summary>
    /// SharePoint mapper for the <see cref="Nhqc3sDocumentContentType"/>.
    /// </summary>
    public class Nhqc3sDocumentMetadataMapper : BaseDgwmDocumentMetadataMapper<Nhqc3sDocumentContentType>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sDocumentMetadataMapper"/> class.
        /// </summary>
        /// <param name="revision">Revision to get data from.</param>
        /// <param name="sharePointFile">The File within SharePoint that uses the content type.</param>
        public Nhqc3sDocumentMetadataMapper(Revision revision, File sharePointFile)
            : base(revision, new Nhqc3sDocumentContentType(sharePointFile))
        {
        }

        /// <summary>
        /// Updates metadata that is not included in the base mapper.
        /// </summary>
        protected override void UpdateAdditionalMetadata()
        {
            var nhqc3sDocument = Revision.Document as Nhqc3sDocument;

            if (nhqc3sDocument == null)
            {
                throw new NullReferenceException(
                    "Document associated with the revision could not be cast to an Nhqc3sDocument type.");
            }

            ContentTypeInstance.DocumentNumber = Revision.DocumentNumberForRevision;
            ContentTypeInstance.DocumentTo = "Insert Document to here...";
            ContentTypeInstance.DocumentFrom = "Insert Document from here...";
            ContentTypeInstance.DocumentSubject = nhqc3sDocument.Title;
            ContentTypeInstance.DocumentReferences = "Insert references here...";
            ContentTypeInstance.SignatureBlock = "Insert signature here...";
            ContentTypeInstance.DocumentEnclosures = "Insert enclosures here...";
            ContentTypeInstance.DocumentAttachments = "Insert attachments here...";
            ContentTypeInstance.CopyTo = "Insert copy to here...";
        }
    }
}
