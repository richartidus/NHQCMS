using System;
using System.IO;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Documents;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;
using Nato.Cms.SharePoint.ContentTypes;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;
using CmsFile = Nato.Cms.Domain.Models.File;
using CmsUser = Nato.Cms.Domain.Models.User;
using SharePointFile = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Service for interacting with SharePoint documents.
    /// </summary>
    public class SharePointDocumentService : IDocumentService
    {
        /// <summary>
        /// URL of the SP list which holds published revisions.
        /// </summary>
        private const string PublishedRevisionsLibraryUrl = "Published_Revisions";

        /// <summary>
        /// Current SharePoint context.
        /// </summary>
        private readonly ClientContext _sharePointContext;

        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Logger for logging information.
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// SharePoint web service helper.
        /// </summary>
        private readonly SharePointWebService _sharePointWebService;

        /// <summary>
        /// SharePoint file handler helper.
        /// </summary>
        private readonly SharePointFileHandler _sharePointFileHandler;

        /// <summary>
        /// Document permission service factory.
        /// </summary>
        private readonly DocumentPermissionServiceFactory _documentPermissionServiceFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SharePointDocumentService"/> class.
        /// </summary>
        /// <param name="sharePointContext">Current SharePoint context.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="logger">Logger for logging information.</param>
        public SharePointDocumentService(ClientContext sharePointContext, UnitOfWork unitOfWork, ILogger logger)
        {
            if (sharePointContext == null)
            {
                throw new ArgumentNullException(nameof(sharePointContext), $"{nameof(sharePointContext)} cannot be null.");
            }

            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), $"{nameof(unitOfWork)} cannot be null.");
            }

            if (logger == null)
            {
                throw new ArgumentNullException(nameof(logger), $"{nameof(logger)} cannot null.");
            }

            _sharePointContext = sharePointContext;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _sharePointWebService = new SharePointWebService(_sharePointContext);
            _sharePointFileHandler = new SharePointFileHandler(_sharePointContext);

            var permissionChecker = new PermissionChecker(_unitOfWork.GetRepository<GlobalPermission>(), _unitOfWork.GetRepository<AccountPermission>());
            _documentPermissionServiceFactory = new DocumentPermissionServiceFactory(unitOfWork, permissionChecker);
        }

        /// <summary>
        /// Checks in the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to check in.</param>
        /// <param name="fileStream">The file <see cref="Stream"/> to store.</param>
        /// <param name="fileType">The <see cref="FileType"/> to store.</param>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        /// <param name="comment">The <see cref="CmsUser"/>'s check in comment.</param>
        public void DraftCheckIn(Revision revision, Stream fileStream, FileType fileType, CmsUser userPerformingAction, string comment)
        {
            var sharePointFile = default(SharePointFile);

            try
            {
                // Try to replace an existing SharePoint file.
                sharePointFile = ReplaceDraftFile(revision, fileStream, fileType);
            }
            catch (RevisionFileNotFoundException)
            {
                // File does not exist, create it instead.
                sharePointFile = CreateDraftFile(revision, fileStream, fileType, userPerformingAction);
            }
            catch (ServerException exception)
            {
                if (exception.ServerErrorCode == SharePointErrorCode.DirectoryNotFound || exception.ServerErrorCode == SharePointErrorCode.FileNotFound)
                {
                    // File does not exist, create it instead.
                    sharePointFile = CreateDraftFile(revision, fileStream, fileType, userPerformingAction);
                }
                else
                {
                    throw;
                }
            }

            // Enforce content type is set correctly.
            EnforceDocumentContentType(revision, sharePointFile);

            // Ensure metadata is synced between SharePoint server properties, CMS database (and the file itself if OpenXML based).
            try
            {
                var metadataSyncFactory = new MetadataSyncFactory(revision, sharePointFile);
                var metadataSync = metadataSyncFactory.GetMetadataSyncForDocumentType();
                metadataSync.Sync();
            }
            catch (MetadataSyncException exception)
            {
                // Log that metadata sync failed, but do not stop the process from continuing.
                _logger.Warn(exception.Message);
            }

            // Check in the draft file.
            _sharePointFileHandler.CheckIn(sharePointFile, comment);
        }

        /// <summary>
        /// Checks out the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to check out.</param>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        public void DraftCheckOut(Revision revision, CmsUser userPerformingAction)
        {
            // Fetch the revision draft file from SharePoint.
            var sharePointFile = GetDraftFile(revision);

            // Check the user can access the revision due to security requirements.
            CheckRevisionSecurityRequirements(revision, userPerformingAction);

            // Ensure user is allowed to check out a draft revision.
            var documentPermissionService = _documentPermissionServiceFactory.GetServiceForDocument(revision.Document, userPerformingAction);
            if (documentPermissionService.CanEditDraft(revision.Document) == false)
            {
                throw new UnauthorizedAccessException("File cannot be checked out as user does not have the required permission.");
            }

            // Check out the file.
            sharePointFile.CheckOut();
            _sharePointContext.ExecuteQuery();
        }

        /// <summary>
        /// Discards the check out of the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to discard check out.</param>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        public void DraftCheckOutDiscard(Revision revision, CmsUser userPerformingAction)
        {
            try
            {
                // Fetch the revision draft file from SharePoint.
                var sharePointFile = GetDraftFile(revision);

                // Check the user can access the revision due to security requirements.
                CheckRevisionSecurityRequirements(revision, userPerformingAction);

                // Ensure that the file is checked out.
                var checkedOutUser = GetFileCheckedOutUser(sharePointFile);
                if (checkedOutUser == null)
                {
                    throw new UnauthorizedAccessException("File is not checked out.");
                }

                // Ensure that the user performing the action has the file checked out.
                if (checkedOutUser.Id != userPerformingAction.Id)
                {
                    throw new UnauthorizedAccessException("File is not checked out to the user attempting to discard the check out.");
                }

                // Discard the check out.
                FileCheckOutDiscard(sharePointFile);
            }
            catch (RevisionFileNotFoundException)
            {
                // Ignore.
            }
            catch (ServerException exception)
            {
                // Ignore if the file could not be found, as it has not been checked in yet.
                if (exception.ServerErrorCode != SharePointErrorCode.FileNotFound)
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// Force discards the check out of the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to force discard check out.</param>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        public void DraftCheckOutForceDiscard(Revision revision, CmsUser userPerformingAction)
        {
            try
            {
                // Fetch the revision draft file from SharePoint.
                var sharePointFile = GetDraftFile(revision);

                // Check the user can access the revision due to security requirements.
                CheckRevisionSecurityRequirements(revision, userPerformingAction);

                // Ensure that the file is checked out.
                var checkedOutUser = GetFileCheckedOutUser(sharePointFile);
                if (checkedOutUser == null)
                {
                    throw new UnauthorizedAccessException("File is not checked out.");
                }

                // Ensure that the user performing the action is allowed to force discard check out.
                if (CanForceDiscardCheckOut(revision, userPerformingAction) == false)
                {
                    throw new UnauthorizedAccessException("File is not associated to the user attempting to discard the check out.");
                }

                // Discard the check out.
                FileCheckOutDiscard(sharePointFile);
            }
            catch (RevisionFileNotFoundException)
            {
                // Ignore.
            }
            catch (ServerException exception)
            {
                // Ignore if the file could not be found, as it has not been checked in yet.
                if (exception.ServerErrorCode != SharePointErrorCode.FileNotFound)
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// Gets whether the draft <see cref="Revision"/> is checked out.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <returns>Whether the draft <see cref="Revision"/> is checked out</returns>
        public bool DraftCheckedOut(Revision revision)
        {
            // Return whether the file is checked out based whether there is currently a checked out user.
            return DraftCheckedOutTo(revision) != null;
        }

        /// <summary>
        /// Gets the <see cref="CmsUser"/> that currently has the draft <see cref="Revision"/> checked out.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <returns>The <see cref="CmsUser"/> that currently has the draft <see cref="Revision"/> checked out.</returns>
        public CmsUser DraftCheckedOutTo(Revision revision)
        {
            var user = default(CmsUser);

            try
            {
                // Fetch the revision draft file from SharePoint.
                var sharePointFile = GetDraftFile(revision);

                // Get the user that has the file checked out.
                user = GetFileCheckedOutUser(sharePointFile);
            }
            catch (RevisionFileNotFoundException)
            {
                // Ignore.
            }
            catch (ServerException exception)
            {
                // Ignore if the file could not be found, as it has not been checked in yet.
                if (exception.ServerErrorCode != SharePointErrorCode.FileNotFound)
                {
                    throw;
                }
            }

            return user;
        }

        /// <summary>
        /// Gets the draft <see cref="Revision"/> file stream.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        /// <returns>The draft <see cref="Revision"/> file stream.</returns>
        public Stream DraftFileStream(Revision revision, CmsUser userPerformingAction)
        {
            // Fetch the revision draft file from SharePoint.
            var sharePointFile = GetDraftFile(revision);

            // Check the user can access the revision due to security requirements.
            CheckRevisionSecurityRequirements(revision, userPerformingAction);

            // Ensure user is allowed to view a draft revision.
            var documentPermissionService = _documentPermissionServiceFactory.GetServiceForDocument(revision.Document, userPerformingAction);
            if (documentPermissionService.CanViewDraft(revision.Document) == false)
            {
                throw new UnauthorizedAccessException("File cannot be viewed as user does not have the required permission.");
            }

            // Fetch the file stream from SharePoint.
            var streamResult = sharePointFile.OpenBinaryStream();
            _sharePointContext.ExecuteQuery();

            // Return the file stream from the result.
            return streamResult.Value;
        }

        /// <summary>
        /// Publishes a draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to publish.</param>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        public void DraftPublish(Revision revision, CmsUser userPerformingAction)
        {
            // Fetch the revision draft stream.
            var fileStream = DraftFileStream(revision, userPerformingAction);

            // Populate the revision published file.
            revision.PublishedFile = new CmsFile(revision.DraftFile.Name, revision.DraftFile.Type, revision.DraftFile.Author);

            // Fetch the list to create the published file within.
            var publishedRevisionList = _sharePointWebService.GetPublishedRevisionList(revision.Document.SubmittedTo());

            // Create published file witin the list and return it.
            var sharePointFile = _sharePointFileHandler.CreateFile(publishedRevisionList, fileStream, revision.PublishedFile.FullFileName);

            // Check in the published file.
            _sharePointFileHandler.CheckIn(sharePointFile, "Published.");

            // Does the file convert to PDF?
            if (sharePointFile.ConvertsToPdf())
            {
                // Wait for conversion to complete.
                VerifyPdfConversion(revision);
            }
        }

        /// <summary>
        /// Gets the published <see cref="Revision"/> file stream.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <param name="revisionFile">The revision <see cref="CmsFile"/> to lookup.</param>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        /// <returns>The published <see cref="Revision"/> file stream.</returns>
        public Stream PublishedFileStream(Revision revision, CmsFile revisionFile, CmsUser userPerformingAction)
        {
            // Fetch the revision published file from SharePoint.
            var sharePointFile = GetPublishedFile(revision, revisionFile);

            // Check the user can access the revision due to security requirements.
            CheckRevisionSecurityRequirements(revision, userPerformingAction);

            // Ensure user is allowed to view a published revision.
            var documentPermissionService = _documentPermissionServiceFactory.GetServiceForDocument(revision.Document, userPerformingAction);
            if (documentPermissionService.HasDocumentPermission(revision.Document, Permission.DocumentsViewPublishedDocuments) == false)
            {
                throw new UnauthorizedAccessException("File cannot be viewed as user does not have the required permission.");
            }

            // Fetch the file stream from SharePoint.
            var streamResult = sharePointFile.OpenBinaryStream();
            _sharePointContext.ExecuteQuery();

            // Return the file stream from the result.
            return streamResult.Value;
        }

        /// <summary>
        /// Checks whether a <see cref="Revision"/> can be access by a <see cref="CmsUser"/> based on the security requirements.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        private static void CheckRevisionSecurityRequirements(Revision revision, CmsUser userPerformingAction)
        {
            if (revision.Releasability.ContainsNation(userPerformingAction.Nationality) == false)
            {
                throw new ReleasabilityException("File cannot be accessed as user does not meet the security requirements.");
            }
        }

        /// <summary>
        /// Replaces the draft <see cref="Revision"/> on SharePoint.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to replace.</param>
        /// <param name="fileStream">The file <see cref="Stream"/> to store.</param>
        /// <param name="fileType">The <see cref="FileType"/> to store.</param>
        /// <returns>The updated draft <see cref="SharePointFile"/>.</returns>
        private SharePointFile ReplaceDraftFile(Revision revision, Stream fileStream, FileType fileType)
        {
            // Try and fetch the existing file.
            var sharePointFile = GetDraftFile(revision);

            // Check the file type is expected.
            if (revision.DraftFile.Type != fileType)
            {
                throw new InvalidFileTypeException($"File type expected: {revision.DraftFile.Type.Extension}");
            }

            // Update the draft file.
            _sharePointFileHandler.UpdateFile(sharePointFile, fileStream);

            // Return the updated draft file.
            return sharePointFile;
        }

        /// <summary>
        /// Creates the draft <see cref="Revision"/> on SharePoint.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to create.</param>
        /// <param name="fileStream">The file <see cref="Stream"/> to store.</param>
        /// <param name="fileType">The <see cref="FileType"/> to store.</param>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        /// <returns>The created draft <see cref="SharePointFile"/>.</returns>
        private SharePointFile CreateDraftFile(Revision revision, Stream fileStream, FileType fileType, CmsUser userPerformingAction)
        {
            // Populate the revision draft file.
            revision.DraftFile = new CmsFile(revision.DocumentNumberForRevision, fileType, userPerformingAction);

            // Fetch the list to cerate the draft file within.
            var draftRevisionList = _sharePointWebService.GetDraftRevisionList(revision.Document.Originator, revision.Document.SubmittedTo());

            // Create draft file witin the list and return it.
            return _sharePointFileHandler.CreateFile(draftRevisionList, fileStream, revision.DraftFile.FullFileName);
        }

        /// <summary>
        /// Discards the check out of the <see cref="SharePointFile"/>.
        /// </summary>
        /// <param name="file">The <see cref="SharePointFile"/> to discard check out.</param>
        private void FileCheckOutDiscard(SharePointFile file)
        {
            file.UndoCheckOut();
            _sharePointContext.ExecuteQuery();
        }

        /// <summary>
        /// Gets whether a <see cref="CmsUser"/> can force discards the check out of the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to force discard check out.</param>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        /// <returns>Whether a <see cref="CmsUser"/> can force discards the check out of the draft <see cref="Revision"/>.</returns>
        private bool CanForceDiscardCheckOut(Revision revision, CmsUser userPerformingAction)
        {
            var returnValue = false;

            // Ensure that the revision has an active collaboration.
            if (revision.ActiveCollaboration != null)
            {
                if (revision.Document is CapabilityTeamDocument)
                {
                    // Check the user is assocaited group and document owner.
                    if (revision.Document.SubmittedTo().IsActive(userPerformingAction)
                        && revision.Document.Originator.Id == userPerformingAction.GetParticipatingEntity().Id)
                    {
                        returnValue = true;
                    }
                }
                else if (revision.Document is ImsDocument)
                {
                    // Check the user own the document.
                    var imsDocument = revision.Document as ImsDocument;
                    returnValue = imsDocument.OriginatingUser.Id == userPerformingAction.Id;
                }
            }

            return returnValue;
        }

        /// <summary>
        /// Gets whether a <see cref="SharePointFile"/> is checked out.
        /// </summary>
        /// <param name="file">The <see cref="SharePointFile"/> to loookup.</param>
        /// <returns>Whether a <see cref="SharePointFile"/> is checked out.</returns>
        private bool IsFileCheckedOut(SharePointFile file)
        {
            return file.CheckOutType != CheckOutType.None;
        }

        /// <summary>
        /// Gets the <see cref="CmsUser"/> that has the <see cref="SharePointFile"/> checked out.
        /// </summary>
        /// <param name="file">The <see cref="SharePointFile"/> to loookup.</param>
        /// <returns>The <see cref="CmsUser"/> that has the <see cref="SharePointFile"/> checked out, or return null when checked out.</returns>
        private CmsUser GetFileCheckedOutUser(SharePointFile file)
        {
            var user = default(CmsUser);

            // Check whether the file is checked out.
            if (IsFileCheckedOut(file))
            {
                // Fetch the checked out user.
                var checkedOutUser = file.CheckedOutByUser;
                _sharePointContext.Load(checkedOutUser);
                _sharePointContext.ExecuteQuery();

                // Fetch the CMS user details.
                user = _unitOfWork.GetRepository<CmsUser>().GetByUsername(checkedOutUser.UserId.NameId);
            }

            return user;
        }

        /// <summary>
        /// Gets the <see cref="Revision"/> draft file.
        /// </summary>
        /// <param name="revision"><see cref="Revision"/> to lookup.</param>
        /// <returns>The <see cref="Revision"/> draft file.</returns>
        private SharePointFile GetDraftFile(Revision revision)
        {
            // Check the revision is valid.
            if (revision == null)
            {
                throw new RevisionFileNotFoundException("Revision not found.");
            }

            // Check the revision has a draft file.
            if (revision.DraftFile == null)
            {
                throw new RevisionFileNotFoundException($"Revision {revision.Id} does not contain a draft file.");
            }

            // Get the document owner web where the revision draft file will be located.
            var documentOwnerWeb = _sharePointWebService.GetDocumentOwnerWeb(revision.Document.Originator);

            // Generate the revision draft file url.
            var serverRelativeUrl = _sharePointWebService.GetServerRelativeUrl(documentOwnerWeb);
            var groupDraftLibraryUrl = SharePointHelper.GetUrlOfString(_sharePointWebService.DraftRevisionListTitle(revision.Document.SubmittedTo()));
            var fileNameUrl = SharePointFilenameValidator.GetValidSharePointFilename(revision.DraftFile.FullFileName);
            var fileUrl = $"{documentOwnerWeb.ServerRelativeUrl}/{groupDraftLibraryUrl}/{fileNameUrl}";
            _logger.Debug($"Generated revision draft file URL: {fileUrl}");

            // Fetch the revision draft file.
            var revisionDraftFile = documentOwnerWeb.GetFileByServerRelativeUrl(fileUrl);
            _sharePointContext.Load(revisionDraftFile);
            _sharePointContext.ExecuteQuery();

            return revisionDraftFile;
        }

        /// <summary>
        /// Gets the <see cref="Revision"/> published file.
        /// </summary>
        /// <param name="revision"><see cref="Revision"/> to lookup.</param>
        /// <param name="revisionFile">The revision <see cref="CmsFile"/> to lookup.</param>
        /// <returns>The <see cref="Revision"/> published file.</returns>
        private SharePointFile GetPublishedFile(Revision revision, CmsFile revisionFile)
        {
            // Check the revision is valid.
            if (revision == null)
            {
                throw new RevisionFileNotFoundException("Revision not found.");
            }

            // Check the revision has a published file.
            if (revisionFile == null)
            {
                throw new RevisionFileNotFoundException($"Revision {revision.Id} does not contain a published file.");
            }

            // Get the group web where the revision published file will be located.
            var groupWeb = _sharePointWebService.GetGroupWeb(revision.Document.SubmittedTo());

            // Generate the revision published file url.
            var serverRelativeUrl = _sharePointWebService.GetServerRelativeUrl(groupWeb);
            var fileNameUrl = SharePointFilenameValidator.GetValidSharePointFilename(revisionFile.FullFileName);
            var fileUrl = $"{groupWeb.ServerRelativeUrl}/{PublishedRevisionsLibraryUrl}/{fileNameUrl}";
            _logger.Debug($"Generated revision published file URL: {fileUrl}");

            // Fetch the revision published file.
            var revisionPublishedFile = groupWeb.GetFileByServerRelativeUrl(fileUrl);
            _sharePointContext.Load(revisionPublishedFile);
            _sharePointContext.ExecuteQuery();

            return revisionPublishedFile;
        }

        /// <summary>
        /// Ensures the the correct <see cref="DocumentContentType"/> is set on the SharePoint file.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to use.</param>
        /// <param name="file">The <see cref="SharePointFile"/> to update.</param>
        private void EnforceDocumentContentType(Revision revision, SharePointFile file)
        {
            // Calculate the document content type from the revision document.
            var contentTypeId = string.Empty;

            switch (revision.Document.Type.Name)
            {
                case "Working Paper":
                    contentTypeId = WorkingPaperContentType.CONTENT_TYPE_ID;
                    break;
                case "Information Paper":
                    contentTypeId = InformationPaperContentType.CONTENT_TYPE_ID;
                    break;
                case "Comment Sheet":
                    contentTypeId = CommentSheetContentType.CONTENT_TYPE_ID;
                    break;
                case "Document":
                    contentTypeId = DocumentPaperContentType.CONTENT_TYPE_ID;
                    break;
                case "Presentation":
                    contentTypeId = PresentationContentType.CONTENT_TYPE_ID;
                    break;
                case "Change Proposal":
                    contentTypeId = ChangeProposalContentType.CONTENT_TYPE_ID;
                    break;
                case "AC/322":
                    contentTypeId = Ac322ContentType.CONTENT_TYPE_ID;
                    break;
                case "Action Sheet":
                    contentTypeId = ActionSheetContentType.CONTENT_TYPE_ID;
                    break;
                case "MCM":
                    contentTypeId = McmDocumentContentType.CONTENT_TYPE_ID;
                    break;
                case "IMSWM":
                    contentTypeId = ImswmDocumentContentType.CONTENT_TYPE_ID;
                    break;
                case "IMSM":
                    contentTypeId = ImsmDocumentContentType.CONTENT_TYPE_ID;
                    break;
                case "NHQC3S":
                    contentTypeId = Nhqc3sDocumentContentType.CONTENT_TYPE_ID;
                    break;
                case "IMSTAM":
                    contentTypeId = ImstamDocumentContentType.CONTENT_TYPE_ID;
                    break;
                default:
                    throw new NotImplementedException("Document type is not implemented.");
            }

            // Load the SharePoint file details.
            _sharePointContext.Load(file);
            _sharePointContext.ExecuteQuery();

            // Set the document content type as required.
            file.ListItemAllFields["ContentTypeId"] = contentTypeId;
            file.ListItemAllFields.Update();
            _sharePointContext.ExecuteQuery();
        }

        /// <summary>
        /// Waits until a published <see cref="Revision"/> has been converted to PDF, or timedout.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        private void VerifyPdfConversion(Revision revision)
        {
            // Compute the PDF file we are trying to file.
            var pdfFileType = _unitOfWork.GetRepository<FileType>().GetPdf();
            var pdfFileName = $"{revision.PublishedFile.Name}.{pdfFileType.Extension}";

            // Time (seconds) to wait before the PDF conversion is considered to have failed.
            const int PDF_CONVERSION_TIMEOUT = 300;

            // Time (milliseconds) to wait before polling SharePoint to see if the PDF file exists yet.
            const int PDF_CONVERSION_CHECK_INTERVAL = 2000;

            // Calculate when we should stop waiting for the conversion.
            var timeoutAfter = DateTime.Now.AddSeconds(PDF_CONVERSION_TIMEOUT);

            // Keep checking whether the file has converted or until the timeout has been passed.
            var conversionComplete = false;
            while (conversionComplete == false && timeoutAfter > DateTime.Now)
            {
                // Wait before we check to give the server a chance.
                Thread.Sleep(PDF_CONVERSION_CHECK_INTERVAL);

                // Fetch the list the published file is located.
                var publishedRevisionList = _sharePointWebService.GetPublishedRevisionList(revision.Document.SubmittedTo());

                // Fetch the files within the list.
                _sharePointContext.Load(publishedRevisionList.RootFolder.Files);
                _sharePointContext.ExecuteQuery();

                // Does the files list contains the converted PDF?
                conversionComplete = publishedRevisionList.RootFolder.Files.Any(file => file.Name == pdfFileName);
            }

            // Has the conversion completed?
            if (conversionComplete)
            {
                // Move current published file (non-PDF) to the original property.
                revision.PublishedOriginalFile = revision.PublishedFile;

                // Set published file to the newly made PDF file.
                revision.PublishedFile = new CmsFile(revision.PublishedOriginalFile.Name, pdfFileType, revision.PublishedOriginalFile.Author);
            }
            else
            {
                // We've timed out!
                throw new PdfConversionTimeoutException($"PDF conversion timed out for revision ID: {revision.Id}.");
            }
        }
    }
}
