using System;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers
{
    public class ImswmDocumentMetadataMapper : BaseDgwmDocumentMetadataMapper<ImswmDocumentContentType>
    {
        public ImswmDocumentMetadataMapper(Revision revision, File sharePointFile)
            : base(revision, new ImswmDocumentContentType(sharePointFile))
        {
        }

        protected override void UpdateAdditionalMetadata()
        {
            var imswmDocument = Revision.Document as ImswmDocument;

            if (imswmDocument == null)
            {
                throw new NullReferenceException(
                    "Document associated with the revision could not be cast to an ImswmDocument type.");
            }

            ContentTypeInstance.DocumentNumber = imswmDocument.DocumentNumber;
            ContentTypeInstance.SilenceProcedure = GetSilenceProcedure(imswmDocument);
            ContentTypeInstance.ActionOfficerName = string.Format(
                "{0} {1}. {2}, {3}", 
                imswmDocument.ActionOfficer.NatoRankTitle.Name, 
                imswmDocument.ActionOfficer.FirstName[0], 
                imswmDocument.ActionOfficer.LastName, 
                imswmDocument.ActionOfficer.GetParticipatingEntity().Abbreviation);
            ContentTypeInstance.DowngradeInstructions = "Insert downgrade instructions here...";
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
