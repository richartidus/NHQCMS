using System;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers
{
    public class Ac322DocumentMetadataMapper : BaseDgwmDocumentMetadataMapper<Ac322ContentType>
    {
        public Ac322DocumentMetadataMapper(File sharePointFile)
            : base(new Ac322ContentType(sharePointFile)) { }

        protected override void UpdateAdditionalMetadata(Revision revision)
        {
            var ac322Document = revision.Document as Ac322Document;

            if (ac322Document == null)
            {
                throw new NullReferenceException(
                    "Document associated with the revision could not be cast to an Ac322Document type.");
            }

            ContentTypeInstance.ActionOfficerName = ac322Document.ActionOfficer.FirstName;
            ContentTypeInstance.DocumentNumbers = ac322Document.DocumentNumber;
            ContentTypeInstance.DocumentSubject = ac322Document.Title;
            ContentTypeInstance.GroupIdentification = ac322Document.SubmittedTo().Name;
            ContentTypeInstance.OriginalLanguage = "English";
            ContentTypeInstance.SignatureBlock = "Signature Block";
            ContentTypeInstance.SignatureHeader = "Signature Header";
        }
    }
}
