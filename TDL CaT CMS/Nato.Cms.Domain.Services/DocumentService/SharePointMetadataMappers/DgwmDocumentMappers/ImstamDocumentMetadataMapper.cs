using System;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers
{
    public class ImstamDocumentMetadataMapper : BaseDgwmDocumentMetadataMapper<ImstamDocumentContentType>
    {
        public ImstamDocumentMetadataMapper(Revision revision, File sharePointFile)
            : base(revision, new ImstamDocumentContentType(sharePointFile))
        {
        }

        protected override void UpdateAdditionalMetadata()
        {
            var imstamDocument = Revision.Document as ImstamDocument;

            if (imstamDocument == null)
            {
                throw new NullReferenceException(
                    "Document associated with the revision could not be cast to an Ac322Document type.");
            }

            ContentTypeInstance.DocumentNumber = imstamDocument.DocumentNumber;
            ContentTypeInstance.ActionOfficerName = string.Format(
                "{0} {1}. {2}, {3}", 
                imstamDocument.ActionOfficer.NatoRankTitle.Name, 
                imstamDocument.ActionOfficer.FirstName[0], 
                imstamDocument.ActionOfficer.LastName, 
                imstamDocument.ActionOfficer.GetParticipatingEntity().Abbreviation);
            ContentTypeInstance.Addressee = imstamDocument.Addressee;
            ContentTypeInstance.DocumentReferences = "Insert references here...";
            ContentTypeInstance.SignatureBlock = "Insert signature here...";
            ContentTypeInstance.DocumentEnclosures = "Insert enclosures here...";
            ContentTypeInstance.DocumentAnnexes = "Insert annexes here...";
            ContentTypeInstance.CopyTo = "Insert copy to here...";
        }
    }
}
