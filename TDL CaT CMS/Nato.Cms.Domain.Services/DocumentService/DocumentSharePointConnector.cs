using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using SharePointFile = Microsoft.SharePoint.Client.File;
using CmsUser = Nato.Cms.Models.Domain.User;
using Document = Nato.Cms.Models.Domain.Document;
using File = Nato.Cms.Models.Domain.File;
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
        /// Unit of Work to use for repository access.
        /// </summary>
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// Logger to write messages to.
        /// </summary>
        private readonly ILogger m_logger;

        /// <summary>
        /// Service to use when checking permissions.
        /// </summary>
        private readonly IPermissionChecker m_permissionChecker;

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
        /// <param name="unitOfWork">Unit of Work to use for repository access.</param>
        /// <param name="logger">Logger to write log messages to.</param>
        public DocumentSharePointConnector(ClientContext context, UnitOfWork unitOfWork, ILogger logger)
        {
            m_context = context;
            m_unitOfWork = unitOfWork;
            m_logger = logger;
            m_permissionChecker = new PermissionChecker(m_unitOfWork.GetRepository<GlobalPermission>(), m_unitOfWork.GetRepository<AccountPermission>());
        }

        /// <summary>
        /// Opens the SP Web for the passed group.
        /// </summary>
        /// <param name="group">The group to open the web of.</param>
        /// <returns>The opened Web.</returns>
        private Web OpenGroupWeb(Group group)
        {
            var groupWebUrl = string.Format("{0}/{1}/{2}",
                GetServerRelativeUrl(),
                GROUPS_CONTAINER_WEB_URL,
                SharePointHelper.GetUrlOfString(group.Name));

            m_logger.Debug("Opening group Web using URL: " + groupWebUrl);

            var groupWeb = m_context.Site.OpenWeb(groupWebUrl);
            return groupWeb;
        }

        /// <summary>
        /// Opens the SP Web for the passed document owner.
        /// </summary>
        /// <param name="documentOwner">The document owner to open the web of.</param>
        /// <returns>The opened Web.</returns>
        private Web OpenDocumentOwnerWeb(DocumentOwner documentOwner)
        {
            var ownerTypeWebTitle = SharePointDraftCreator.GetOwnerTypeContainerSiteTitle(documentOwner.GetType());
            var ownerTypeWebUrl = SharePointHelper.GetUrlOfString(ownerTypeWebTitle);

            var ownerWebUrl = string.Format("{0}/{1}/{2}",
                GetServerRelativeUrl(),
                ownerTypeWebUrl,
                SharePointHelper.GetUrlOfString(documentOwner.Name));

            m_logger.Debug("Opening document owner Web using URL: " + ownerWebUrl);

            var ownerWeb = m_context.Site.OpenWeb(ownerWebUrl);
            return ownerWeb;
        }

        /// <summary>
        /// Gets the server relative URL for the base web of the SharePoint context.
        /// </summary>
        /// <returns>Server relative URL to the Web of the ClientContext.</returns>
        private string GetServerRelativeUrl()
        {
            var contextWeb = m_context.Web;

            m_context.Load(contextWeb, web => web.ServerRelativeUrl);
            m_context.ExecuteQuery();

            return contextWeb.ServerRelativeUrl;
        }

        /// <summary>
        /// Generates the URL to a file which has been published to a group.
        /// Returned URL can only be opened using a the Web object of the group the revision is published to.
        /// </summary>
        /// <param name="revision">The revision to get the file URL of.</param>
        /// <returns>File URL as string.</returns>
        private string GenerateRevisionPublishedFileUrl(CapabilityTeamDocumentRevision revision)
        {
            var groupWeb = OpenGroupWeb(revision.Document.SubmittedTo());
            m_context.Load(groupWeb, web => web.ServerRelativeUrl);
            m_context.ExecuteQuery();

            var fileNameUrl = SharePointFilenameValidator.GetValidSharePointFilename(revision.File.FullFileName);

            var revisionUrl = string.Format("{0}/{1}/{2}",
                groupWeb.ServerRelativeUrl,
                PUBLISHED_REVISIONS_LIBRARY_URL,
                fileNameUrl);

            m_logger.Debug("Generated published file URL: " + revisionUrl);

            return revisionUrl;
        }

        /// <summary>
        /// Generates the URL to a file which is in draft status.
        /// Returned URL can only be opened using a the Web object of the document owner the revision is published to.
        /// </summary>
        /// <param name="revision">The revision to get the file URL of.</param>
        /// <returns>File URL as string.</returns>
        private string GenerateRevisionDraftFileUrl(CapabilityTeamDocumentRevision revision)
        {
            var documentOwnerWeb = OpenDocumentOwnerWeb(revision.Document.Originator);
            m_context.Load(documentOwnerWeb, web => web.ServerRelativeUrl);
            m_context.ExecuteQuery();

            var groupDraftLibraryTitle = string.Format("{0} Drafts", revision.Document.SubmittedTo().Name);
            var groupDraftLibraryUrl = SharePointHelper.GetUrlOfString(groupDraftLibraryTitle);

            var draftFileName = SharePointFilenameValidator.GetValidSharePointFilename(revision.File.FullFileName);
            if (revision.Status == RevisionStatus.Approved)
            {
                var draftFiles = GetFilesFromLibraryList(documentOwnerWeb, groupDraftLibraryUrl);
                if (!draftFiles.Any(file => file.Name == draftFileName))
                {
                    draftFileName = Path.GetFileNameWithoutExtension(draftFileName) + ".docx";
                }
            }

            var fileNameUrl = SharePointFilenameValidator.GetValidSharePointFilename(draftFileName);

            var revisionUrl = string.Format("{0}/{1}/{2}",
                documentOwnerWeb.ServerRelativeUrl,
                groupDraftLibraryUrl,
                fileNameUrl);

            m_logger.Debug("Generated draft file URL: " + revisionUrl);

            return revisionUrl;
        }

        /// <summary>
        /// Gets the files from the specified list
        /// </summary>
        /// <param name="documentOwnerWeb">SharePoint web containing the library</param>
        /// <param name="libraryUrl">The url of the library</param>
        /// <returns></returns>
        private FileCollection GetFilesFromLibraryList(Web documentOwnerWeb, string libraryUrl)
        {
            var libraryList =
                documentOwnerWeb.GetList(string.Format("{0}/{1}", documentOwnerWeb.ServerRelativeUrl,
                    libraryUrl));

            m_context.Load(libraryList,list=>list.RootFolder.Files);
            m_context.ExecuteQuery();

            return libraryList.RootFolder.Files;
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

        private bool IsCollaboratorOriginator(CapabilityTeamDocumentRevision revision, SystemUser systemUser)
        {
            var returnValue = false;
            if (revision.ActiveCollaboration != null)
            {
                if (systemUser.IsActiveInGroup(revision.Document.SubmittedTo()) 
                    && systemUser.ParticipatingEntity.Id == revision.Document.Originator.Id)
                {
                    returnValue = true;
                }
            }
            return returnValue;
        }

        /// <summary>
        /// Disgard the checkout without, discarding any changes made by others
        /// </summary>
        /// <param name="document"></param>
        /// <param name="discardingUser"></param>
        public void ForceDiscardCheckout(Document document, SystemUser discardingUser)
        {
            var revision = GetDraftRevision(document);
            var file = GetDraftRevisionFile(revision);

            m_context.Load(file);
            m_context.ExecuteQuery();
            m_logger.Trace("Discarding checkout on file: " + file.ServerRelativeUrl);

            if (!IsCollaboratorOriginator(revision, discardingUser))
            {
                throw new UnauthorizedAccessException("User is not a collaboration originator.");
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

        private CapabilityTeamDocumentRevision GetDraftRevision(Document document)
        {
            var revision = document.GetUnpublishedRevision();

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

            var documentPermissionService = new DocumentPermissionService(m_permissionChecker, user);

            if (!documentPermissionService.CanEditDraft(document))
            {
                throw new UnauthorizedAccessException(
                    "User does not have the correct permissions to check out the draft.");
            }

            DraftCheckOut(revision);
        }


        /// <summary>
        /// Gets the draft SharePoint file of a published/draft revision.
        /// </summary>
        /// <param name="revision">The revision to find the draft file of.</param>
        /// <returns>The draft file for the revision.</returns>
        public SharePointFile GetDraftRevisionFile(CapabilityTeamDocumentRevision revision)
        {
            m_logger.Trace("Getting draft revision file for revision: " + revision.Id);

            if (revision.Status != RevisionStatus.Draft && revision.Status != RevisionStatus.ApprovalPending)
            {
                m_logger.Trace("Revision " + revision.Id + " does not have draft status.");
            }
            if (revision.File == null)
            {
                m_logger.Trace("Revision " + revision.Id + " does not contain a file in the CMS DB.");
                throw new RevisionFileNotFoundException("Revision does not contain a File.");
            }

            var ownerWeb = OpenDocumentOwnerWeb(revision.Document.Originator);
            var fileUrl = GenerateRevisionDraftFileUrl(revision);

            m_logger.Debug("Getting SP file at URL: " + fileUrl);

            var file = GetDraftFile(ownerWeb, fileUrl);
            return file;
        }

        /// <summary>
        /// Gets a draft file from a SharePoint web.
        /// </summary>
        /// <param name="ownerWeb">The Web for the owner of the file.</param>
        /// <param name="fileServerRelativeUrl">The URL to the file relative to the server.</param>
        /// <returns>SharePoint file retrieved from the Web.</returns>
        private SharePointFile GetDraftFile(Web ownerWeb, string fileServerRelativeUrl)
        {
            var draftFile = ownerWeb.GetFileByServerRelativeUrl(fileServerRelativeUrl);
            return draftFile;
        }

        /// <summary>
        /// Gets a published file from a SharePoint web.
        /// </summary>
        /// <param name="revision">The revision to get the published file of.</param>
        /// <returns>SharePoint file for the revision.</returns>
        private SharePointFile GetPublishedRevisionFile(CapabilityTeamDocumentRevision revision)
        {
            if (revision.File == null)
            {
                throw new RevisionFileNotFoundException("Revision does not contain a File.");
            }

            var groupWeb = OpenGroupWeb(revision.Document.SubmittedTo());
            var fileUrl = GenerateRevisionPublishedFileUrl(revision);

            m_logger.Debug("Getting SP file at URL: " + fileUrl);

            var file = groupWeb.GetFileByServerRelativeUrl(fileUrl);
            return file;
        }

        private void DraftCheckOut(CapabilityTeamDocumentRevision draftRevision)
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

        /// <summary>
        /// Checks in a draft document to SharePoint.
        /// </summary>
        /// <param name="draftRevision">The CMS DB draft revision to check in for.</param>
        /// <param name="postedFile">The submitted file to check in.</param>
        /// <param name="checkInComment">Comment to check the file in with.</param>
        /// <param name="author">The user performing the check in.</param>
        public void CheckInDraft(CapabilityTeamDocumentRevision draftRevision, HttpPostedFileBase postedFile, string checkInComment, SystemUser author)
        {
            var fileType = m_unitOfWork.GetRepository<FileType>()
                .GetFileTypeFromFileName(postedFile.FileName);

            CheckInDraft(draftRevision, fileType, postedFile.InputStream, checkInComment, author);
        }

        /// <summary>
        /// Checks in a draft document to SharePoint.
        /// </summary>
        /// <param name="draftRevision">The CMS DB draft revision to check in for.</param>
        /// <param name="fileType">The type of file to be check in.</param>
        /// <param name="fileStream">The stream containing the files contents.</param>
        /// <param name="checkInComment">Comment to check the file in with.</param>
        /// <param name="author">The user performing the check in.</param>
        public void CheckInDraft(CapabilityTeamDocumentRevision draftRevision, FileType fileType, Stream fileStream, string checkInComment, SystemUser author)
        {
            try
            {
                var existingSpFile = GetDraftRevisionFile(draftRevision);
                m_context.Load(existingSpFile, file => file.Name);
                m_context.ExecuteQuery();

                CheckInExistingDraftFile(existingSpFile, draftRevision, fileStream, checkInComment);
            }
            catch (RevisionFileNotFoundException)
            {
                CheckInDraftAndCreateFileModel(draftRevision, fileType, fileStream, checkInComment, author);
            }
            catch (ServerException exception)
            {
                if (exception.ServerErrorCode == SharePointErrorCode.DIRECTORY_NOT_FOUND
                    || exception.ServerErrorCode == SharePointErrorCode.FILE_NOT_FOUND)
                {
                    CheckInDraftAndCreateFileModel(draftRevision, fileType, fileStream, checkInComment, author);
                }
                else
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// Checks in a draft and creates the File object within the CMS database.
        /// </summary>
        /// <param name="draftRevision">Revision the check in is for.</param>
        /// <param name="fileType">The file type being checked in.</param>
        /// <param name="fileStream">The stream of the file to check in.</param>
        /// <param name="checkInComment">Comment to check in with.</param>
        /// <param name="author">User performing the check in.</param>
        private void CheckInDraftAndCreateFileModel(CapabilityTeamDocumentRevision draftRevision, FileType fileType, Stream fileStream, string checkInComment,
            SystemUser author)
        {
            CheckInNewDraftFile(draftRevision, fileStream, fileType, checkInComment);
            var cmsFile = new File(draftRevision.DocumentNumberForRevision, fileType, author.CmsUser);
            draftRevision.AttachFile(cmsFile);
            m_unitOfWork.GetRepository<CapabilityTeamDocumentRevision>().Save(draftRevision);
        }

        private void CheckInNewDraftFile(CapabilityTeamDocumentRevision draftRevision, Stream fileStream, FileType fileType, string checkInComment)
        {
            var sharePointDraftCreator = new SharePointDraftCreator(m_context);
            sharePointDraftCreator.SaveDraftAndCheckIn(checkInComment, draftRevision, fileStream, fileType);
        }

        private void CheckInExistingDraftFile(SharePointFile file, CapabilityTeamDocumentRevision draftRevision, Stream fileStream, string checkInComment)
        {
            var fileSaveInformation = new FileSaveBinaryInformation { ContentStream = fileStream };
            file.SaveBinary(fileSaveInformation);

            var fields = file.ListItemAllFields;
            fields["ContentTypeId"] = draftRevision.Document.SharePointContentType.GetId();
            fields["Classification"] = draftRevision.Classification.Name;
            if (!string.Equals(draftRevision.Releasability.DisplayName, Releasability.NONE_RELEASABILITY_NAME, StringComparison.OrdinalIgnoreCase))
            {
                fields["Releasability"] = string.Format("Releasable to {0}", draftRevision.Releasability.DisplayName);
            }
            fields["DocumentDate"] = DateTime.Now.ToString("u");
            fields["DocumentNumber"] = draftRevision.DocumentNumberForRevision;
            fields["Meeting"] = draftRevision.Meeting.Number;
            fields["Revision"] = draftRevision.RevisionNumber;
            fields["Originator"] = draftRevision.Document.Originator.Abbreviation;
            fields["DocumentGroup"] = draftRevision.Meeting.Group.DocumentPrefix;
            fields["Title"] = draftRevision.Document.Title;

            var changeProposal = draftRevision.Document as ChangeProposal;
            if (changeProposal != null)
            {
                fields["ConfigurationItemVersion"] = changeProposal.ConfigurationItem.Name;
                fields["CoordinatedImplementation"] = changeProposal.CoordinatedImplementationRequired.ToString().ToLower();
            }

            fields.Update();

            m_context.Load(file, f => f.CheckOutType);
            m_context.ExecuteQuery();
            if (file.CheckOutType != CheckOutType.None)
            {
                file.CheckIn(checkInComment, CheckinType.MinorCheckIn);
            }

            m_context.ExecuteQuery();
        }

        public Stream GetDraftStream(CapabilityTeamDocumentRevision draftRevision, SystemUser userRequesting)
        {
            var documentPermissionService = new RevisionPermissionService(draftRevision, userRequesting);
            documentPermissionService.CheckUserCanView();

            var file = GetDraftRevisionFile(draftRevision);

            var streamResult = file.OpenBinaryStream();
            m_context.ExecuteQuery();

            return streamResult.Value;
        }

        /// <summary>
        /// Given a document revision, return the document from SharePoint.
        /// </summary>
        /// <param name="revision">The revision to get from SharePoint.</param>
        /// <param name="userRequesting">The user requesting the file.</param>
        /// <returns>The file requested from SharePoint.</returns>
        /// <exception cref="RevisionFileNotFoundException">File does not exist in SharePoint.</exception>
        /// <exception cref="BasePermissionException">Thrown if requesting user does not have permission to access the file.</exception>
        public Stream GetRevisionStream(CapabilityTeamDocumentRevision revision, SystemUser userRequesting)
        {
            var documentPermissionService = new RevisionPermissionService(revision, userRequesting);
            documentPermissionService.CheckUserCanView();

            var file = GetPublishedRevisionFile(revision);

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

        /// <summary>
        /// Publishes a draft revision to the group.
        /// </summary>
        /// <param name="draftRevision">The revision to publish.</param>
        /// <returns>SharePoint file of the published revision.</returns>
        public SharePointFile PublishDraft(CapabilityTeamDocumentRevision draftRevision)
        {
            var draftFile = GetDraftRevisionFile(draftRevision);
            var stream = draftFile.OpenBinaryStream();

            var targetList = GetPublishedRevisionsList(draftRevision);

            m_context.Load(draftFile, file => file.Name);
            m_context.ExecuteQuery();

            var spFileHandler = new SharePointFileHandler(m_context);

            var publishedFile = spFileHandler.StoreFileInList(targetList, draftFile.Name, stream.Value);
            m_context.ExecuteQuery();

            if (publishedFile.ConvertsToPdf())
            {
                publishedFile = VerifyPdfConversion(draftRevision, publishedFile);
            }

            var publishedFileFields = publishedFile.ListItemAllFields;

            publishedFileFields["ContentTypeId"] = draftRevision.Document.SharePointContentType.GetId();
            publishedFileFields["Classification"] = draftRevision.Classification.Name;
            if (!string.Equals(draftRevision.Releasability.DisplayName, Releasability.NONE_RELEASABILITY_NAME, StringComparison.OrdinalIgnoreCase))
            {
                publishedFileFields["Releasability"] = string.Format("Releasable to {0}", draftRevision.Releasability.DisplayName);
            }
            publishedFileFields["DocumentDate"] = DateTime.Now.ToString("u");
            publishedFileFields["DocumentNumber"] = draftRevision.DocumentNumberForRevision;
            publishedFileFields["Meeting"] = draftRevision.Meeting.Number;
            publishedFileFields["Revision"] = draftRevision.RevisionNumber;
            publishedFileFields["Originator"] = draftRevision.Document.Originator.Abbreviation;
            publishedFileFields["DocumentGroup"] = draftRevision.Meeting.Group.DocumentPrefix;
            publishedFileFields["Title"] = draftRevision.Document.Title;

            var changeProposal = draftRevision.Document as ChangeProposal;
            if (changeProposal != null)
            {
                publishedFileFields["ConfigurationItemVersion"] = changeProposal.ConfigurationItem.Name;
                publishedFileFields["CoordinatedImplementation"] = changeProposal.CoordinatedImplementationRequired.ToString().ToLower();
            }

            publishedFileFields.Update();
            m_context.ExecuteQuery();

            return publishedFile;
        }

        /// <summary>
        /// Gets the list that stores draft documents for the document owner and group.
        /// </summary>
        /// <returns>List for draft documents owned by the owner and targets the document group.</returns>
        private List GetPublishedRevisionsList(CapabilityTeamDocumentRevision draftRevision)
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

        /// <summary>
        /// Checks to see if an uploaded document has been converted to a PDF by the SharePoint server.
        /// </summary>
        /// <param name="revision">The revision that has been published.</param>
        /// <param name="originalFile">The current file that has been published but has not been converted.</param>
        private SharePointFile VerifyPdfConversion(CapabilityTeamDocumentRevision revision, SharePointFile originalFile)
        {
            //Time (seconds) to wait before the PDF conversion is considered to have failed.
            const int PDF_CONVERSION_TIMEOUT = 30;

            //Time (milliseconds) to wait before polling SharePoint to see if the PDF file exists yet.
            const int PDF_CONVERSION_CHECK_INTERVAL = 1000;

            var pdfFile = default(SharePointFile);

            var sharePointConnector = new DocumentSharePointConnector(m_context, m_unitOfWork, m_logger);
            var publishedList = sharePointConnector.GetPublishedRevisionsList(revision);

            var pdfFileType = m_unitOfWork.GetRepository<FileType>().GetPdf();
            var pdfFileName = Path.GetFileNameWithoutExtension(originalFile.Name) + ".pdf";

            var startTime = DateTime.Now;
            var secondsSinceFirstCheck = default(double);

            do
            {
                Thread.Sleep(PDF_CONVERSION_CHECK_INTERVAL);

                m_context.Load(publishedList.RootFolder.Files);
                m_context.ExecuteQuery();

                pdfFile = publishedList.RootFolder.Files.FirstOrDefault(file => file.Name == pdfFileName);
                if (pdfFile != null)
                {
                    revision.File.Type = pdfFileType;
                    m_unitOfWork.GetRepository<File>().Save(revision.File);
                }

                var currentTime = DateTime.Now;
                var timePassed = currentTime - startTime;
                secondsSinceFirstCheck = timePassed.TotalSeconds;
            } while (secondsSinceFirstCheck <= PDF_CONVERSION_TIMEOUT
                && revision.File.Type.Id != pdfFileType.Id);

            if (revision.File.Type.Id != pdfFileType.Id)
            {
                var errorMessage = string.Format("PDF conversion timed out for revision ID: {0}.", revision.Id);
                m_logger.Error(errorMessage);
                throw new PdfConversionTimeoutException(errorMessage);
            }

            return pdfFile;
        }
    }
}
