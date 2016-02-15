using System;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers
{
    public class Ac322DocumentMetadataMapper : BaseDgwmDocumentMetadataMapper<Ac322ContentType>
    {
        public Ac322DocumentMetadataMapper(Revision revision, File sharePointFile)
            : base(revision, new Ac322ContentType(sharePointFile))
        {
        }

        protected override void UpdateAdditionalMetadata()
        {
            var ac322Document = Revision.Document as Ac322Document;

            if (ac322Document == null)
            {
                throw new NullReferenceException(
                    "Document associated with the revision could not be cast to an Ac322Document type.");
            }

            ContentTypeInstance.ActionOfficerName = string.Format(
                "{0} {1}. {2}, {3}", 
                ac322Document.ActionOfficer.NatoRankTitle.Name, 
                ac322Document.ActionOfficer.FirstName[0], 
                ac322Document.ActionOfficer.LastName, 
                ac322Document.ActionOfficer.GetParticipatingEntity().Abbreviation);
            ContentTypeInstance.DocumentNumbers = ac322Document.DocumentNumber;
            ContentTypeInstance.DocumentSubject = ac322Document.Title;
            ContentTypeInstance.GroupIdentification = ac322Document.SubmittedTo().Name;
            ContentTypeInstance.OriginalLanguage = "English";
            ContentTypeInstance.SignatureBlock = "Insert signature here...";
            ContentTypeInstance.SignatureHeader = "Note by the Secretary";
            ContentTypeInstance.Ac322DocumentType =
                EnumHelper.GetValueDisplayName<Ac322DocumentSubType>(ac322Document.SubType);
        }
    }
}
