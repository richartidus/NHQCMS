using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Client;
using Nato.Cms.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Documents;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.SharePoint;
using File = Nato.Cms.Domain.Models.File;
using Group = Nato.Cms.Domain.Models.Group;
using SharePointFile = Microsoft.SharePoint.Client.File;
using Nato.Cms.Domain.Models.Extensions;
using CmsUser = Nato.Cms.Domain.Models.User;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Class for working with SharePoint documents related to a document within the CMS database.
    /// </summary>
    public class DocumentSharePointConnector
    {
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
        /// Context to use when working with SharePoint.
        /// </summary>
        private readonly ClientContext m_context;

        /// <summary>
        /// Logger to write messages to.
        /// </summary>
        private readonly ILogger m_logger;

        /// <summary>
        /// Service to use when checking permissions.
        /// </summary>
        private readonly IPermissionChecker m_permissionChecker;

        /// <summary>
        /// Unit of Work to use for repository access.
        /// </summary>
        private readonly UnitOfWork m_unitOfWork;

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
            m_permissionChecker = new PermissionChecker(
                m_unitOfWork.GetRepository<GlobalPermission>(),
                m_unitOfWork.GetRepository<AccountPermission>());
        }

        /// <summary>
        /// Opens the SP Web for the passed group.
        /// </summary>
        /// <param name="group">The group to open the web of.</param>
        /// <returns>The opened Web.</returns>
        private Web OpenGroupWeb(Group group)
        {
            var groupWebUrl = string.Format(
                "{0}/{1}/{2}",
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

            var ownerWebUrl = string.Format(
                "{0}/{1}/{2}",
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
        private string GenerateRevisionPublishedFileUrl(Revision revision, File revisionFile)
        {
            var groupWeb = OpenGroupWeb(revision.Document.SubmittedTo());
            m_context.Load(groupWeb, web => web.ServerRelativeUrl);
            m_context.ExecuteQuery();

            var fileNameUrl = SharePointFilenameValidator.GetValidSharePointFilename(revisionFile.FullFileName);

            var revisionUrl = string.Format(
                "{0}/{1}/{2}",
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
        private string GenerateRevisionDraftFileUrl(Revision revision)
        {
            var documentOwnerWeb = OpenDocumentOwnerWeb(revision.Document.Originator);
            m_context.Load(documentOwnerWeb, web => web.ServerRelativeUrl);
            m_context.ExecuteQuery();

            var groupDraftLibraryTitle = string.Format("{0} Drafts", revision.Document.SubmittedTo().Name);
            var groupDraftLibraryUrl = SharePointHelper.GetUrlOfString(groupDraftLibraryTitle);

            var draftFileName = SharePointFilenameValidator.GetValidSharePointFilename(revision.DraftFile.FullFileName);
            if (revision.Status == RevisionStatus.Approved)
            {
                var draftFiles = GetFilesFromLibraryList(documentOwnerWeb, groupDraftLibraryUrl);
                if (!draftFiles.Any(file => file.Name == draftFileName))
                {
                    draftFileName = Path.GetFileNameWithoutExtension(draftFileName) + ".docx";
                }
            }

            var fileNameUrl = SharePointFilenameValidator.GetValidSharePointFilename(draftFileName);

            var revisionUrl = string.Format(
                "{0}/{1}/{2}",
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
                documentOwnerWeb.GetList(
                    string.Format(
                        "{0}/{1}",
                        documentOwnerWeb.ServerRelativeUrl,
                        libraryUrl));

            m_context.Load(libraryList, list => list.RootFolder.Files);
            m_context.ExecuteQuery();

            return libraryList.RootFolder.Files;
        }

        public void DraftDiscardCheckOut(Document document, CmsUser userDiscarding)
        {
            var revision = GetDraftRevision(document);
            var file = GetDraftRevisionFile(revision);

            m_context.Load(file);
            m_context.ExecuteQuery();
            m_logger.Trace("Discarding checkout on file: " + file.ServerRelativeUrl);

            if (!FileIsCheckedOutToUser(file, userDiscarding))
            {
                throw new UnauthorizedAccessException(
                    "File is not checked out to the user attempting to discard the check out.");
            }

            file.UndoCheckOut();
            m_context.ExecuteQuery();
        }

        private bool IsCollaboratorOriginator(Revision revision, CmsUser User)
        {
            var returnValue = false;
            if (revision.ActiveCollaboration != null)
            {
                if (revision.Document is CapabilityTeamDocument)
                {
                    if (revision.Document.SubmittedTo().IsActiveInGroup(User)
                        && User.GetParticipatingEntity().Id == revision.Document.Originator.Id)
                    {
                        returnValue = true;
                    }
                }
                else if (revision.Document is ImsDocument)
                {
                    var imsDocument = revision.Document as ImsDocument;
                    returnValue = imsDocument.OriginatingUser.Equals(User);
                }
            }

            return returnValue;
        }

        /// <summary>
        /// Disgard the checkout without, discarding any changes made by others
        /// </summary>
        /// <param name="document"></param>
        /// <param name="discardingUser"></param>
        public void ForceDiscardCheckout(Document document, CmsUser discardingUser)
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

        private bool FileIsCheckedOutToUser(SharePointFile file, CmsUser user)
        {
            var checkedOutToUser = false;

            var checkedOutToSpUser = file.CheckedOutByUser;
            m_context.Load(checkedOutToSpUser, spUser => spUser.UserId);
            m_context.ExecuteQuery();

            if (string.Equals(
                checkedOutToSpUser.UserId.NameId,
                user.Email,
                StringComparison.CurrentCultureIgnoreCase))
            {
                checkedOutToUser = true;
            }

            return checkedOutToUser;
        }

        private Revision GetDraftRevision(Document document)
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
        public void DraftCheckOut(Document document, CmsUser user)
        {
            var revision = GetDraftRevision(document);

            var documentPermissionFactory = new DocumentPermissionServiceFactory(
                m_unitOfWork,
                m_permissionChecker);
            var documentPermissionService = documentPermissionFactory.GetServiceForDocument(document, user);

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
        public SharePointFile GetDraftRevisionFile(Revision revision)
        {
            m_logger.Trace("Getting draft revision file for revision: " + revision.Id);

            if (revision.Status != RevisionStatus.Draft && revision.Status != RevisionStatus.ApprovalPending)
            {
                m_logger.Trace("Revision " + revision.Id + " does not have draft status.");
            }

            if (revision.DraftFile == null)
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
        public SharePointFile GetPublishedRevisionFile(Revision revision, File revisionFile)
        {
            if (revisionFile == null)
            {
                throw new RevisionFileNotFoundException("Revision does not contain a File.");
            }

            var groupWeb = OpenGroupWeb(revision.Document.SubmittedTo());
            var fileUrl = GenerateRevisionPublishedFileUrl(revision, revisionFile);

            m_logger.Debug("Getting SP file at URL: " + fileUrl);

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
                throw new FileExtensionErrorException(
                    string.Format("Could not get extension from string '{0}'.", fileName));
            }

            return fileExtension.Replace(".", string.Empty);
        }

        /// <summary>
        /// Checks in a draft document to SharePoint.
        /// </summary>
        /// <param name="draftRevision">The CMS DB draft revision to check in for.</param>
        /// <param name="postedFile">The submitted file to check in.</param>
        /// <param name="checkInComment">Comment to check the file in with.</param>
        /// <param name="author">The user performing the check in.</param>
        public void CheckInDraft(
            Revision draftRevision,
            HttpPostedFileBase postedFile,
            string checkInComment,
            CmsUser author)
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
        public void CheckInDraft(
            Revision draftRevision,
            FileType fileType,
            Stream fileStream,
            string checkInComment,
            CmsUser author)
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
                if (exception.ServerErrorCode == SharePointErrorCode.DirectoryNotFound
                    || exception.ServerErrorCode == SharePointErrorCode.FileNotFound)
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
        private void CheckInDraftAndCreateFileModel(
            Revision draftRevision,
            FileType fileType,
            Stream fileStream,
            string checkInComment,
            CmsUser author)
        {
            CheckInNewDraftFile(draftRevision, fileStream, fileType, checkInComment);
            var cmsFile = new File(draftRevision.DocumentNumberForRevision, fileType, author);
            draftRevision.DraftFile = cmsFile;
            m_unitOfWork.GetRepository<Revision>().Save(draftRevision);
        }

        private void CheckInNewDraftFile(
            Revision draftRevision,
            Stream fileStream,
            FileType fileType,
            string checkInComment)
        {
            var sharePointDraftCreator = new SharePointDraftCreator(m_context, m_logger);
            sharePointDraftCreator.SaveDraftAndCheckIn(checkInComment, draftRevision, fileStream, fileType);
        }

        private void CheckInExistingDraftFile(
            SharePointFile file,
            Revision draftRevision,
            Stream fileStream,
            string checkInComment)
        {
            // Need to take Stream to a type of stream that can be edited so OpenXML can be changed.
            var editableStream = new MemoryStream((int)fileStream.Length);
            fileStream.CopyTo(editableStream);
            fileStream.Dispose();

            using (var transaction = m_unitOfWork.GetRepository<Revision>().BeginTransaction())
            {
                try
                {
                    editableStream.Position = 0;
                    var fileSaveInformation = new FileSaveBinaryInformation { ContentStream = editableStream };
                    file.SaveBinary(fileSaveInformation);
                    file.Context.ExecuteQuery();

                    try
                    {
                        var metadataSyncFactory = new MetadataSyncFactory(draftRevision, file);
                        var metadataSync = metadataSyncFactory.GetMetadataSyncForDocumentType();
                        metadataSync.Sync();
                    }
                    catch (MetadataSyncException)
                    {
                    }

                    m_context.ExecuteQuery();
                    m_unitOfWork.GetRepository<Revision>().Save(draftRevision);

                    m_context.Load(file, f => f.CheckOutType);
                    m_context.ExecuteQuery();
                    if (file.CheckOutType != CheckOutType.None)
                    {
                        file.CheckIn(checkInComment, CheckinType.MinorCheckIn);
                    }

                    m_context.ExecuteQuery();

                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public Stream GetDraftStream(Revision draftRevision, CmsUser userRequesting)
        {
            var documentPermissionFactory = new DocumentPermissionServiceFactory(
                m_unitOfWork,
                m_permissionChecker);
            var documentPermissionService = documentPermissionFactory.GetServiceForDocument(draftRevision.Document, userRequesting);
            documentPermissionService.CanViewDraft(draftRevision.Document);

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
        public Stream GetRevisionStream(Revision revision, File revisionFile, CmsUser userRequesting)
        {
            var documentPermissionFactory = new DocumentPermissionServiceFactory(
                m_unitOfWork,
                m_permissionChecker);
            var documentPermissionService = documentPermissionFactory.GetServiceForDocument(revision.Document, userRequesting);
            documentPermissionService.HasDocumentPermission(
                revision.Document,
                Permission.DocumentsViewPublishedDocuments);

            var file = GetPublishedRevisionFile(revision, revisionFile);

            var streamResult = file.OpenBinaryStream();
            try
            {
                m_context.ExecuteQuery();
            }
            catch (ServerException ex)
            {
                if (ex.ServerErrorCode == SharePointErrorCode.CouldNotOpenFile)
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
        public SharePointFile PublishDraft(Revision draftRevision)
        {
            var draftFile = GetDraftRevisionFile(draftRevision);
            var sharePointStream = draftFile.OpenBinaryStream();

            var targetList = GetPublishedRevisionsList(draftRevision);

            m_context.Load(draftFile, file => file.Name);
            m_context.ExecuteQuery();

            var stream = new MemoryStream();
            sharePointStream.Value.CopyTo(stream);

            var spFileHandler = new SharePointFileHandler(m_context);

            var publishedFile = spFileHandler.StoreFileInList(targetList, draftFile.Name, stream);
            m_context.ExecuteQuery();

            draftRevision.PublishedFile = new File(
                draftRevision.DraftFile.Name,
                draftRevision.DraftFile.Type,
                draftRevision.DraftFile.Author,
                DateTimeOffset.UtcNow.DateTime);

            if (publishedFile.ConvertsToPdf())
            {
                publishedFile = VerifyPdfConversion(draftRevision);
            }

            return publishedFile;
        }

        /// <summary>
        /// Gets the list that stores draft documents for the document owner and group.
        /// </summary>
        /// <returns>List for draft documents owned by the owner and targets the document group.</returns>
        private List GetPublishedRevisionsList(Revision draftRevision)
        {
            var containerWebs = m_context.Web.Webs;
            m_context.Load(containerWebs);
            m_context.ExecuteQuery();

            var containerWeb = containerWebs.First(web => web.Title == GROUPS_CONTAINER_WEB_NAME);

            m_context.Load(containerWeb, web => web.Webs);
            m_context.ExecuteQuery();

            var ownerWeb = containerWeb.Webs.First(web => web.Title == draftRevision.Document.SubmittedTo().Name);
            m_context.Load(ownerWeb, web => web.Lists);
            m_context.ExecuteQuery();

            var draftsList = ownerWeb.Lists.FirstOrDefault(list => list.Title == PUBLISHED_REVISIONS_LIBRARY_NAME);
            return draftsList;
        }

        /// <summary>
        /// Checks to see if an uploaded document has been converted to a PDF by the SharePoint server.
        /// </summary>
        /// <param name="revision">The revision that has been published.</param>
        private SharePointFile VerifyPdfConversion(Revision revision)
        {
            // Time (seconds) to wait before the PDF conversion is considered to have failed.
            const int PDF_CONVERSION_TIMEOUT = 300;

            // Time (milliseconds) to wait before polling SharePoint to see if the PDF file exists yet.
            const int PDF_CONVERSION_CHECK_INTERVAL = 2000;

            var pdfFile = default(SharePointFile);
            var pdfFileType = m_unitOfWork.GetRepository<FileType>().GetPdf();

            var startTime = DateTime.Now;
            var secondsSinceFirstCheck = default(double);

            do
            {
                Thread.Sleep(PDF_CONVERSION_CHECK_INTERVAL);

                try
                {
                    pdfFile = EnsurePdfPublished(revision);
                }
                catch (PublishedPdfNotFoundException)
                {
                    // This needs to be caught so pdfFile stays null and loop runs again.
                }

                var currentTime = DateTime.Now;
                var timePassed = currentTime - startTime;
                secondsSinceFirstCheck = timePassed.TotalSeconds;
            }
            while (secondsSinceFirstCheck <= PDF_CONVERSION_TIMEOUT
                   && revision.PublishedFile.Type.Id != pdfFileType.Id);

            if (revision.PublishedFile.Type.Id != pdfFileType.Id)
            {
                var errorMessage = string.Format("PDF conversion timed out for revision ID: {0}.", revision.Id);
                m_logger.Error(errorMessage);
                throw new PdfConversionTimeoutException(errorMessage);
            }

            return pdfFile;
        }

        /// <summary>
        /// Checks if a revision has a PDF version of its database file in the published SharePoint list.
        /// Updates the revision's file to the PDF file type if the PDF file does exist.
        /// </summary>
        /// <param name="revision">The revision to check for a PDF file of.</param>
        /// <returns>The SharePoint file that contains the published PDF.</returns>
        /// <exception cref="PublishedPdfNotFoundException">Thrown if a published PDF does not exist for the revision in SharePoint.</exception>
        public SharePointFile EnsurePdfPublished(Revision revision)
        {
            var sharePointConnector = new DocumentSharePointConnector(m_context, m_unitOfWork, m_logger);
            var pdfFileName = Path.GetFileNameWithoutExtension(revision.PublishedFile.FullFileName) + ".pdf";

            var publishedList = sharePointConnector.GetPublishedRevisionsList(revision);
            m_context.Load(publishedList.RootFolder.Files);
            m_context.ExecuteQuery();

            var pdfFile = publishedList.RootFolder.Files.FirstOrDefault(file => file.Name == pdfFileName);

            if (pdfFile == null)
            {
                throw new PublishedPdfNotFoundException(
                    string.Format(
                        "Could not find a published PDF for revision ID {0} ({1}). The list '{2}' in SharePoint web '{3}' does not contain a file named '{4}'.",
                        revision.Id,
                        revision.DocumentNumberForRevision,
                        publishedList.Title,
                        publishedList.ParentWebUrl,
                        pdfFileName));
            }

            UpdateRevisionPublishedFileToPdf(revision);

            return pdfFile;
        }

        /// <summary>
        /// Updates the <see cref="Revision"/> object so published <see cref="File"/> properties correctly
        /// reflect the state of the files within SharePoint after a PDF conversion.
        /// </summary>
        /// <param name="revision"><see cref="Revision"/> with published <see cref="File"/> that has been converted to PDF.</param>
        private void UpdateRevisionPublishedFileToPdf(Revision revision)
        {
            // Move current published file (non-PDF) to the original property.
            revision.PublishedOriginalFile = revision.PublishedFile;

            // Set published file to the newly made PDF file.
            revision.PublishedFile = new File(
                revision.PublishedOriginalFile.Name,
                m_unitOfWork.GetRepository<FileType>().GetPdf(),
                revision.PublishedOriginalFile.Author,
                DateTimeOffset.UtcNow.DateTime);
        }
    }
}
