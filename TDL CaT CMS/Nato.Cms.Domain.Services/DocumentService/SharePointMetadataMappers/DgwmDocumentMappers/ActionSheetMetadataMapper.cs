using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Services.UserService.AspNet;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers
{
    class ActionSheetMetadataMapper : BaseDgwmDocumentMetadataMapper<ActionSheetContentType>
    {
        public ActionSheetMetadataMapper(File sharePointFile)
            : base(new ActionSheetContentType(sharePointFile)) { }

        protected override void UpdateAdditionalMetadata(Revision revision)
        {
            var ac322Document = revision.Document as Ac322Document;

            if (ac322Document == null)
            {
                throw new NullReferenceException(
                    "Document associated with the revision could not be cast to an Ac322Document type.");
            }
            ContentTypeInstance.ActionOfficerName = string.Format("{0} {1}. {2}, {3}",
                ac322Document.ActionOfficer.NatoRankTitle.Name, ac322Document.ActionOfficer.FirstName[0],
                ac322Document.ActionOfficer.LastName, ac322Document.ActionOfficer.GetParticipatingEntity().Abbreviation);
            ContentTypeInstance.SignatureBlock = "Insert signature here...";

            ContentTypeInstance.Originator = string.Format("{0} {1}. {2}, {3}",
                ac322Document.ActionOfficer.NatoRankTitle.Name, ac322Document.ActionOfficer.FirstName[0],
                ac322Document.ActionOfficer.LastName, ac322Document.ActionOfficer.GetParticipatingEntity().Abbreviation);

            ContentTypeInstance.Addressee = ac322Document.Addressee;
            ContentTypeInstance.SeenBy = "";
            ContentTypeInstance.ConcurrenceBy = "";
            ContentTypeInstance.InputFrom = "";
        }
    }
}
