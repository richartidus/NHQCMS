using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers
{
    /// <summary>
    /// SharePoint mapper for the <see cref="McmDocumentContentType"/>.
    /// </summary>
    public class McmDocumentMetadataMapper : BaseDgwmDocumentMetadataMapper<McmDocumentContentType>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="McmDocumentMetadataMapper"/> class.
        /// </summary>
        /// <param name="revision">Revision to get data from.</param>
        /// <param name="sharePointFile">The File within SharePoint that uses the content type.</param>
        public McmDocumentMetadataMapper(Revision revision, File sharePointFile)
            : base(revision, new McmDocumentContentType(sharePointFile))
        {
        }

        /// <summary>
        /// Updates metadata that is not included in the base mapper.
        /// </summary>
        protected override void UpdateAdditionalMetadata()
        {
            var mcmDocument = Revision.Document as McmDocument;

            if (mcmDocument == null)
            {
                throw new NullReferenceException(
                    "Document associated with the revision could not be cast to an McmDocument type.");
            }

            ContentTypeInstance.DocumentNumber = mcmDocument.DocumentNumber;
            ContentTypeInstance.DocumentReferences = "Insert references here...";
            ContentTypeInstance.SignatureBlock = "Insert signature here...";
            ContentTypeInstance.DocumentAnnexes = "Insert annexes here...";
            ContentTypeInstance.DocumentEnclosures = "Insert enclosures here...";
            ContentTypeInstance.CopyTo = "Insert copy to here...";
            ContentTypeInstance.ActionOfficerName = mcmDocument.FormattedActionOfficers();
        }
    }
}
