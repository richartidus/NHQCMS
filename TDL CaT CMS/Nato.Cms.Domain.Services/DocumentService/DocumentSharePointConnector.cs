using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using SharePointFile = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService
{
    public class DocumentSharePointConnector
    {
        private ClientContext m_context;

        public DocumentSharePointConnector(ClientContext context)
        {
            m_context = context;
        }

        private SharePointFile GetDraftRevisionFile(Revision draftRevision)
        {
            if (draftRevision.Status != RevisionStatus.Draft)
            {
                throw new NotDraftRevisionException("Revision does not have Draft status.");
            }

            var sharePointFileHandler = new SharePointFileHandler(m_context);
            var baseWeb = sharePointFileHandler.GetBaseWeb();

            var documentOwner = draftRevision.Document.Originator;
            var ownerWebUrl = string.Format("{0}/{1}/{2}",
                baseWeb.ServerRelativeUrl,
                SharePointDraftCreator.GetOwnerTypeContainerSiteTitle(documentOwner.GetType().BaseType),
                SharePointHelper.GetUrlOfString(documentOwner.Name));
            var ownerWeb = m_context.Site.OpenWeb(ownerWebUrl);

            var fileUrl = string.Format("{0}/{1}/{2}",
                ownerWebUrl,
                SharePointHelper.GetUrlOfString(draftRevision.Meeting.Group.Name + " Drafts"),
                SharePointHelper.GetUrlOfString(draftRevision.File.FullFileName));

            var file = ownerWeb.GetFileByServerRelativeUrl(fileUrl);
            return file;
        }

        public void CheckOutDraft(Revision draftRevision)
        {
            var file = GetDraftRevisionFile(draftRevision);
            file.CheckOut();
            m_context.ExecuteQuery();
        }

        public void CheckInDraft(Revision draftRevision, string checkInComment)
        {
            var file = GetDraftRevisionFile(draftRevision);
            file.CheckIn(checkInComment, CheckinType.MinorCheckIn);
            m_context.ExecuteQuery();
        }
    }
}
