using System;
using System.IO;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using SharePointFile = Microsoft.SharePoint.Client.File;
using CmsUser = Nato.Cms.Models.Domain.User;

namespace Nato.Cms.Domain.Services.DocumentService
{
    public class DocumentSharePointConnector
    {
        private readonly ClientContext m_context;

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
            if (draftRevision.File == null)
            {
                throw new RevisionFileNotFoundException("Revision does not contain a File.");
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

        public void DraftDiscardCheckOut(Revision draftRevision)
        {
            var file = GetDraftRevisionFile(draftRevision);
            file.UndoCheckOut();
            m_context.ExecuteQuery();
        }

        public void CheckInDraft(Revision draftRevision, Stream fileStream, string checkInComment)
        {
            try
            {
                var file = GetDraftRevisionFile(draftRevision);
                CheckInExistingDraftFile(file, fileStream, checkInComment);
            }
            catch (RevisionFileNotFoundException)
            {
                CheckInNewDraftFile(draftRevision, fileStream, checkInComment);
            }
            catch (ServerException exception)
            {
                if (exception.ServerErrorCode == SharePointErrorCode.DIRECTORY_NOT_FOUND
                    || exception.ServerErrorCode == SharePointErrorCode.FILE_NOT_FOUND)
                {
                    CheckInNewDraftFile(draftRevision, fileStream, checkInComment);
                }
                else
                {
                    throw;
                }
            }
        }

        private void CheckInNewDraftFile(Revision draftRevision, Stream fileStream, string checkInComment)
        {
            var sharePointDraftCreator = new SharePointDraftCreator(m_context, draftRevision, fileStream);
            sharePointDraftCreator.SaveDraftAndCheckIn(checkInComment);
        }

        private void CheckInExistingDraftFile(SharePointFile file, Stream fileStream, string checkInComment)
        {
            var fileSaveInformation = new FileSaveBinaryInformation { ContentStream = fileStream };
            file.SaveBinary(fileSaveInformation);

            file.CheckIn(checkInComment, CheckinType.MinorCheckIn);
            m_context.ExecuteQuery();
        }

        public Stream GetDraftStream(Revision draftRevision)
        {
            var file = GetDraftRevisionFile(draftRevision);

            var streamResult = file.OpenBinaryStream();
            m_context.ExecuteQuery();

            return streamResult.Value;
        }
    }
}
