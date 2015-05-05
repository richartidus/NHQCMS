using System;
using System.IO;
using System.Linq;
using System.Web;
using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using SharePointFile = Microsoft.SharePoint.Client.File;
using CmsUser = Nato.Cms.Models.Domain.User;
using Group = Nato.Cms.Models.Domain.Group;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Class for working with SharePoint documents related to a document within the CMS database.
    /// </summary>
    public class DocumentSharePointConnector
    {
        /// <summary>
        /// Context to use when working with SharePoint.
        /// </summary>
        private readonly ClientContext m_context;

        /// <summary>
        /// Logger to write messages to.
        /// </summary>
        private readonly ILogger m_logger;

        /// <summary>
        /// Name of the SP site which contains group sub sites.
        /// </summary>
        private const string GROUPS_CONTAINER_WEB_NAME = "Groups";

        /// <summary>
        /// URL of the SP site which contains group sub sites.
        /// </summary>
        private const string GROUPS_CONTAINER_WEB_URL = "Groups";

        /// <summary>
        /// Name of the SP list which holds published revisions.
        /// </summary>
        private const string PUBLISHED_REVISIONS_LIBRARY_NAME = "Published Revisions";

        /// <summary>
        /// URL of the SP list which holds published revisions.
        /// </summary>
        private const string PUBLISHED_REVISIONS_LIBRARY_URL = "Published_Revisions";

        /// <summary>
        /// Create a new instance of DocumentSharePointConnector.
        /// </summary>
        /// <param name="context">The SharePoint context to work with.</param>
        public DocumentSharePointConnector(ClientContext context, ILogger logger)
        {
            m_context = context;
            m_logger = logger;
        }

        public void DraftDiscardCheckOut(Document document, SystemUser userDiscarding)
        {
            var revision = GetDraftRevision(document);
            var file = GetDraftRevisionFile(revision);

            m_context.Load(file);
            m_context.ExecuteQuery();
            m_logger.Trace("Discarding checkout on file: " + file.ServerRelativeUrl);

            if (!FileIsCheckedOutToUser(file, userDiscarding))
            {
                throw new UnauthorizedAccessException("File is not checked out to the user attempting to discard the check out.");
            }

            file.UndoCheckOut();
            m_context.ExecuteQuery();
        }

        private bool FileIsCheckedOutToUser(SharePointFile file, SystemUser user)
        {
            var checkedOutToUser = false;

            var checkedOutToSpUser = file.CheckedOutByUser;
            m_context.Load(checkedOutToSpUser, spUser => spUser.Email);
            m_context.ExecuteQuery();

            if (String.Equals(checkedOutToSpUser.Email, user.Email, StringComparison.CurrentCultureIgnoreCase))
            {
                checkedOutToUser = true;
            }

            return checkedOutToUser;
        }

        private Revision GetDraftRevision(Document document)
        {
            var revision = document.GetDraft();

            if (revision == null)
            {
                throw new RevisionNotFoundException("No draft revision.");
            }

            return revision;
        }

        /// <summary>
        /// Checks out a draft to a user.
        /// </summary>
        /// <param name="document">The document containing the draft to check out.</param>
        /// <param name="user">The user to check the draft out to.</param>
        public void DraftCheckOut(Document document, SystemUser user)
        {
            var revision = GetDraftRevision(document);

            if (!UserCanEditDrafts(user, revision.Meeting.Group, document.Originator))
            {
                throw new UnauthorizedAccessException(
                    "User does not have the correct permissions to check out the draft.");
            }

            DraftCheckOut(revision);
        }

        private SharePointFile GetDraftRevisionFile(Revision draftRevision)
        {
            m_logger.Trace("Getting draft revision file for revision: " + draftRevision.Id);

            if (draftRevision.Status != RevisionStatus.Draft && draftRevision.Status != RevisionStatus.ApprovalPending)
            {
                m_logger.Trace("Revision " + draftRevision.Id + " does not have draft status.");
                throw new NotDraftRevisionException("Revision does not have Draft status.");
            }
            if (draftRevision.File == null)
            {
                m_logger.Trace("Revision " + draftRevision.Id + " does not contain a file in the CMS DB.");
                throw new RevisionFileNotFoundException("Revision does not contain a File.");
            }

            m_logger.Trace("Getting base web.");
            var sharePointFileHandler = new SharePointFileHandler(m_context);
            var baseWeb = sharePointFileHandler.GetBaseWeb();

            var documentOwner = draftRevision.Document.Originator;
            var ownerWebUrl = string.Format("{0}/{1}/{2}",
                baseWeb.ServerRelativeUrl,
                SharePointDraftCreator.GetOwnerTypeContainerSiteTitle(documentOwner.GetType().BaseType),
                SharePointHelper.GetUrlOfString(documentOwner.Name));
            m_logger.Trace("Owner web URL is: " + ownerWebUrl);
            var ownerWeb = m_context.Site.OpenWeb(ownerWebUrl);

            var fileUrl = string.Format("{0}/{1}/{2}",
                ownerWebUrl,
                SharePointHelper.GetUrlOfString(draftRevision.Meeting.Group.Name + " Drafts"),
                SharePointHelper.GetUrlOfString(draftRevision.File.FullFileName));
            
            m_logger.Trace("SP file URL is: " + fileUrl);

            var file = ownerWeb.GetFileByServerRelativeUrl(fileUrl);
            return file;
        }

        private SharePointFile GetRevisionFile(Revision revision)
        {
            if (revision.File == null)
            {
                throw new RevisionFileNotFoundException("Revision does not contain a File.");
            }

            var sharePointFileHandler = new SharePointFileHandler(m_context);
            var baseWeb = sharePointFileHandler.GetBaseWeb();

            var group = revision.Meeting.Group;
            var groupWebUrl = string.Format("{0}/{1}/{2}",
                baseWeb.ServerRelativeUrl,
                GROUPS_CONTAINER_WEB_URL,
                SharePointHelper.GetUrlOfString(group.Name));
            var groupWeb = m_context.Site.OpenWeb(groupWebUrl);

            var fileUrl = string.Format("{0}/{1}/{2}", groupWebUrl, PUBLISHED_REVISIONS_LIBRARY_URL, SharePointHelper.GetUrlOfString(revision.File.FullFileName));

            var file = groupWeb.GetFileByServerRelativeUrl(fileUrl);
            return file;
        }

        private void DraftCheckOut(Revision draftRevision)
        {
            var file = GetDraftRevisionFile(draftRevision);
            file.CheckOut();
            m_context.ExecuteQuery();
        }

        /// <summary>
        /// Gets the file extension from a file name.
        /// </summary>
        /// <param name="fileName">File name or path containing the extension to extract.</param>
        /// <returns>File extension with the dot removed.</returns>
        public static string GetFileExtension(string fileName)
        {
            var fileExtension = Path.GetExtension(fileName);

            if (fileExtension == null)
            {
                throw new FileExtensionErrorException(string.Format("Could not get extension from string '{0}'.", fileName));
            }

            return fileExtension.Replace(".", "");
        }

        public void CheckInDraft(Revision draftRevision, HttpPostedFileBase postedFile, string checkInComment, UnitOfWork unitOfWork, SystemUser author)
        {
            try
            {
                var existingSpFile = GetDraftRevisionFile(draftRevision);
                m_context.Load(existingSpFile, file => file.Name);
                m_context.ExecuteQuery();
                var existingExtension = GetFileExtension(existingSpFile.Name);

                var existingFileType = unitOfWork.GetRepository<FileType>().Get(type =>
                    type.Extension == existingExtension).First();

                if (postedFile.ContentType != existingFileType.ContentType)
                {
                    throw new InconsistentContentTypeException("Posted file has a different content type to the SharePoint file.");
                }

                CheckInExistingDraftFile(existingSpFile, draftRevision, postedFile.InputStream, checkInComment);
            }
            catch (RevisionFileNotFoundException)
            {
                CheckInDraftAndCreateFileModel(draftRevision, postedFile, checkInComment, unitOfWork, author);
            }
            catch (ServerException exception)
            {
                if (exception.ServerErrorCode == SharePointErrorCode.DIRECTORY_NOT_FOUND
                    || exception.ServerErrorCode == SharePointErrorCode.FILE_NOT_FOUND)
                {
                    CheckInDraftAndCreateFileModel(draftRevision, postedFile, checkInComment, unitOfWork, author);
                }
                else
                {
                    throw;
                }
            }
        }

        private void CheckInDraftAndCreateFileModel(Revision draftRevision, HttpPostedFileBase file, string checkInComment,
            UnitOfWork unitOfWork, SystemUser author)
        {
            var fileExtension = GetFileExtension(file.FileName);
            var fileType = unitOfWork.GetRepository<FileType>().Get(type =>
                type.Extension == fileExtension
                && type.ContentType == file.ContentType).First();
            CheckInNewDraftFile(draftRevision, file.InputStream, fileType, checkInComment);
            var cmsFile = new Models.Domain.File(draftRevision.Document.DocumentNumber,
                fileType, author.CmsUser);
            draftRevision.AttachFile(cmsFile);
            unitOfWork.GetRepository<Revision>().Save(draftRevision);
        }

        private void CheckInNewDraftFile(Revision draftRevision, Stream fileStream, FileType fileType, string checkInComment)
        {
            var sharePointDraftCreator = new SharePointDraftCreator(m_context, draftRevision, fileStream, fileType);
            sharePointDraftCreator.SaveDraftAndCheckIn(checkInComment);
        }

        private void CheckInExistingDraftFile(SharePointFile file, Revision draftRevision, Stream fileStream, string checkInComment)
        {
            var fileSaveInformation = new FileSaveBinaryInformation { ContentStream = fileStream };
            file.SaveBinary(fileSaveInformation);

            var fields = file.ListItemAllFields;
            fields["Classification"] = draftRevision.Classification.Name;
            fields["Releasability"] = draftRevision.Releasability.Name;
            fields["DocumentDate"] = DateTime.Now.ToString("u");
            fields["DocumentNumber"] = draftRevision.Document.DocumentNumberBase;
            fields["Meeting"] = draftRevision.Meeting.Number;
            fields["Revision"] = draftRevision.RevisionNumber;
            fields["Originator"] = draftRevision.Document.Originator.Abbreviation;
            fields["DocumentGroup"] = draftRevision.Meeting.Group.DocumentPrefix;
            fields["Title"] = draftRevision.Document.Title;
            fields.Update();

            m_context.Load(file, f => f.CheckOutType);
            m_context.ExecuteQuery();
            if (file.CheckOutType != CheckOutType.None)
            {
                file.CheckIn(checkInComment, CheckinType.MinorCheckIn);
            }
            
            m_context.ExecuteQuery();
        }

        public Stream GetDraftStream(Revision draftRevision)
        {
            var file = GetDraftRevisionFile(draftRevision);

            var streamResult = file.OpenBinaryStream();
            m_context.ExecuteQuery();

            return streamResult.Value;
        }

        /// <summary>
        /// Given a document revision, return the document from SharePoint.
        /// </summary>
        /// <exception cref="RevisionFileNotFoundException">File does not exist in SharePoint.</exception>
        /// <param name="revision"></param>
        /// <returns></returns>
        public Stream GetRevisionStream(Revision revision)
        {
            var file = GetRevisionFile(revision);

            var streamResult = file.OpenBinaryStream();
            try
            {
                m_context.ExecuteQuery();
            }
            catch (ServerException ex)
            {
                if (ex.ServerErrorCode == SharePointErrorCode.COULD_NOT_OPEN_FILE)
                {
                    throw new RevisionFileNotFoundException(ex.Message);
                }
                else
                {
                    throw;
                }
            }

            return streamResult.Value;
        }

        public static bool UserCanEditDrafts(SystemUser user, Group group, DocumentOwner documentOwner)
        {
            var userCanEditDrafts = false;

            var userRoleInGroup = user.GetRoleInGroup(group);

            switch (userRoleInGroup)
            {
                case Account.Roles.Administrator:
                case Account.Roles.Manager:
                    userCanEditDrafts = true;
                    break;
                case Account.Roles.HeadOfDelegation:
                case Account.Roles.User:
                    userCanEditDrafts = user.CmsUser.GetParticipatingEntity().Id == documentOwner.Id;
                    break;
            }

            return userCanEditDrafts;
        }

        /// <summary>
        /// Publishes a draft revision to the group.
        /// </summary>
        /// <param name="draftRevision">The revision to publish.</param>
        /// <returns>SharePoint file of the published revision.</returns>
        public SharePointFile PublishDraft(Revision draftRevision)
        {
            var draftFile = GetDraftRevisionFile(draftRevision);
            var stream = draftFile.OpenBinaryStream();

            var targetList = GetPublishedRevisionsList(draftRevision);

            m_context.Load(draftFile, file => file.Name);
            m_context.ExecuteQuery();

            var spFileHandler = new SharePointFileHandler(m_context);
            var publishedFile = spFileHandler.StoreFileInList(targetList, draftFile.Name, stream.Value);

            draftFile.DeleteObject();

            m_context.ExecuteQuery();

            return publishedFile;
        }

        /// <summary>
        /// Gets the list that stores draft documents for the document owner and group.
        /// </summary>
        /// <returns>List for draft documents owned by the owner and targets the document group.</returns>
        public List GetPublishedRevisionsList(Revision draftRevision)
        {
            var containerWebs = m_context.Web.Webs;
            m_context.Load(containerWebs);
            m_context.ExecuteQuery();

            var containerWeb = containerWebs.First(web => web.Title == GROUPS_CONTAINER_WEB_NAME);

            m_context.Load(containerWeb, web => web.Webs);
            m_context.ExecuteQuery();

            var ownerWeb = containerWeb.Webs.First(web => web.Title == draftRevision.Meeting.Group.Name);
            m_context.Load(ownerWeb, web => web.Lists);
            m_context.ExecuteQuery();

            var draftsList = ownerWeb.Lists.FirstOrDefault(list => list.Title == PUBLISHED_REVISIONS_LIBRARY_NAME);
            return draftsList;
        }
    }
}
