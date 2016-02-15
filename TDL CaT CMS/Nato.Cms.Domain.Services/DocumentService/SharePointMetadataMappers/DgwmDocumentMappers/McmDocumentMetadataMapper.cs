using System;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers
{
    public class McmDocumentMetadataMapper : BaseDgwmDocumentMetadataMapper<McmDocumentContentType>
    {
        public McmDocumentMetadataMapper(Revision revision, File sharePointFile)
            : base(revision, new McmDocumentContentType(sharePointFile))
        {
        }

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
            ContentTypeInstance.ActionOfficerName = string.Format(
                "{0} {1}. {2}, {3}", 
                mcmDocument.ActionOfficer.NatoRankTitle.Name, 
                mcmDocument.ActionOfficer.FirstName[0], 
                mcmDocument.ActionOfficer.LastName, 
                mcmDocument.ActionOfficer.GetParticipatingEntity().Abbreviation);
        }
    }
}
