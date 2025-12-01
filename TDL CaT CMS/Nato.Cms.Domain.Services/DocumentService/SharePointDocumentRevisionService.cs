using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Documents;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;
using Nato.Cms.SharePoint.ContentTypes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using File = Nato.Cms.Domain.Models.File;
using SharePointFile = Microsoft.SharePoint.Client.File;
using User = Nato.Cms.Domain.Models.User;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Implementation of for a document revision service for SharePoint.
    /// </summary>
    public class SharePointDocumentRevisionService : IDocumentRevisionService
    {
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
        /// Service to use when working with files for <see cref="ImsHeaderLogo"/>s.
        /// </summary>
        private readonly IImsHeaderLogoFileService _imsHeaderLogoFileService;

        /// <summary>
        /// Service for interaction with <see cref="ImsDocumentViewConfiguration"/> entities.
        /// </summary>
        private readonly ImsDocumentViewConfigurationService _imsDocumentViewConfigurationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="SharePointDocumentRevisionService"/> class.
        /// </summary>
        /// <param name="sharePointContext">Current SharePoint context.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="logger">Logger for logging information.</param>
        /// <param name="imsHeaderLogoFileService">Service to use when working with files for <see cref="ImsHeaderLogo"/>s.</param>
        /// <param name="imsDocumentViewConfigurationService">Service for interaction with <see cref="ImsDocumentViewConfiguration"/> entities.</param>
        public SharePointDocumentRevisionService(
            ClientContext sharePointContext,
            UnitOfWork unitOfWork,
            ILogger logger,
            IImsHeaderLogoFileService imsHeaderLogoFileService,
            ImsDocumentViewConfigurationService imsDocumentViewConfigurationService)
        {
            if (sharePointContext == null)
            {
                throw new ArgumentNullException(nameof(sharePointContext), $"{nameof(sharePointContext)} cannot be null.");
            }

            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork), $"{nameof(unitOfWork)} cannot be null.");
            _logger = logger ?? throw new ArgumentNullException(nameof(logger), $"{nameof(logger)} cannot null.");
            _sharePointWebService = new SharePointWebService(sharePointContext);
            _sharePointFileHandler = new SharePointFileHandler(sharePointContext);
            _imsHeaderLogoFileService = imsHeaderLogoFileService ?? throw new ArgumentNullException(nameof(imsHeaderLogoFileService), $"{nameof(imsHeaderLogoFileService)} cannot null.");

            var permissionChecker = new PermissionChecker(_unitOfWork.GetRepository<GlobalPermission>(), _unitOfWork.GetRepository<AccountPermission>());
            _documentPermissionServiceFactory = new DocumentPermissionServiceFactory(unitOfWork, permissionChecker, this);
            _imsDocumentViewConfigurationService = imsDocumentViewConfigurationService
                ?? throw new ArgumentNullException(nameof(imsDocumentViewConfigurationService), "Cannot be null");
        }

        /// <summary>
        /// Deletes the draft <see cref="Revision"/> (and <see cref="Document"/> if only drafts exist).
        /// </summary>
        /// <param name="revision">The draft <see cref="Revision"/> that is to be deleted.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        /// <exception cref="ModelInvalidException">Exception thrown if the <see cref="Revision"/> is not in a valid state.</exception>
        public void DraftDelete(Revision revision, User userPerformingAction)
        {
            // Make sure the revision is in the draft state.
            if (revision.Status.IsDeletable() == false)
            {
                throw new ModelInvalidException("Revision is not in deletable status.", nameof(Revision));
            }

            // If we have a draft file, fetch the SharePoint file details associated to it.
            var sharePointFile = default(SharePointFile);
            if (revision.DraftFile != null && DraftExists(revision))
            {
                //sharePointFile = GetDraftFileDetails(revision);
            }

            using (var transaction = _unitOfWork.GetRepository<Revision>().BeginTransaction())
            {
                try
                {
                    var hasOnlyDraftRevision = revision.Document.OnlyContainsDrafts;

                    // Remove any associated collaborations from the database.
                    DeleteAssociatedCollaborations(revision);

                    // If we have a draft file, delete it from the database.
                    if (revision.DraftFile != null)
                    {
                        _unitOfWork.GetRepository<File>().Delete(revision.DraftFile.Id);
                    }

                    // Delete the draft revision from the database.
                    var revisionDocumentId = revision.Document.Id;
                    var revisionDocument = _unitOfWork.GetRepository<Document>().Get(revisionDocumentId);
                    _unitOfWork.GetRepository<Revision>().Delete(revision.Id);

                    // Update title to title of new last revision
                    var newLatestRevision = revisionDocument.Revisions
                        .Where(r => r.Id != revision.Id)
                        .LastOrDefault();

                    // 7498 newLatestRevision will be null if we're trying to delete
                    // a newly added draft. Guard against null reference exception.
                    if (newLatestRevision != null)
                    {
                        revisionDocument.Title = newLatestRevision.Title;
                    }

                    // If we only have a draft revision...
                    if (hasOnlyDraftRevision)
                    {
                        // Delete any associated document attachments from the database.
                        DeleteAssociatedAttachments(revisionDocumentId);

                        // Delete any associated view configuration from the database.
                        DeleteAssociatedViewConfiguration(revisionDocument);

                        // Delete the document.
                        _unitOfWork.GetRepository<Document>().Delete(revisionDocumentId);
                    }

                    // If we have a draft file, delete it from the SharePoint.
                    if (sharePointFile != null)
                    {
                        _sharePointFileHandler.DeleteFile(sharePointFile);
                    }

                    transaction.Commit();
                }
                catch (Exception exception)
                {
                    // Log an error, and rollback the database transaction.
                    _logger.LogUnhandledException(exception);
                    transaction.Rollback();

                    throw;
                }
            }
        }

        /// <summary>
        /// Gets whether a draft <see cref="Revision"/> exists.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <returns>Whether a draft <see cref="Revision"/> exists.</returns>
        public bool DraftExists(Revision revision)
        {
            bool draftExists = false;

            try
            {
                // Fetch the revision draft file from SharePoint.
                //GetDraftFileDetails(revision);

                // Draft exist!
                draftExists = true;
            }
            catch (RevisionFileNotFoundException)
            {
                // Ignore.
            }
            catch (ServerException exception)
            {
                // Ignore if the file could not be found, as it has not been checked in yet.
                if (exception.ServerErrorCode != SharePointErrorCode.FileNotFound && exception.ServerErrorCode != SharePointErrorCode.DirectoryNotFound)
                {
                    throw;
                }
            }

            return draftExists;
        }

        /// <summary>
        /// Checks in the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to check in.</param>
        /// <param name="fileStream">The file <see cref="Stream"/> to store.</param>
        /// <param name="fileType">The <see cref="FileType"/> to store.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        /// <param name="comment">The <see cref="User"/>'s check in comment.</param>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS properties.</param>
        public void DraftCheckIn(Revision revision, Stream fileStream, FileType fileType, User userPerformingAction, string comment, bool prioritizeCms = false)
        {
            var sharePointFile = default(SharePointFile);

            // Does a draft revision already exist?
            if (DraftExists(revision))
            {
                // Replace the existing SharePoint file.
                sharePointFile = ReplaceDraftFile(revision, fileStream, fileType, userPerformingAction);
            }
            else
            {
                // Create a new draft file.
                sharePointFile = CreateDraftFile(revision, fileStream, fileType, userPerformingAction);
            }

            // Enforce content type is set correctly.
            EnforceDocumentContentType(revision, sharePointFile);

            // Ensure metadata is synced between SharePoint server properties, CMS database (and the file itself if OpenXML based).
            try
            {
                var revisionStream = sharePointFile.LoadToMemoryStream();
                var adapterFactory = new AdapterFactory(sharePointFile, revisionStream, _imsHeaderLogoFileService, DraftExists(revision));
                var metadataAdapter = adapterFactory.GetAdapter();
                var metadataSyncFactory = new MetadataSyncFactory(revision, metadataAdapter);
                var metadataSync = metadataSyncFactory.GetMetadataSync();
                metadataSync.Sync(prioritizeCms);

                if (metadataAdapter.ModifiesStream)
                {
                    sharePointFile.SaveBinary(revisionStream);
                }
            }
            catch (MetadataSyncException)
            {
                _sharePointFileHandler.CheckOutDiscard(sharePointFile);
                throw;
            }

            // Check in the draft file.
            _sharePointFileHandler.CheckIn(sharePointFile, comment);
        }

        /// <summary>
        /// Checks out the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to check out.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        public void DraftCheckOut(Revision revision, User userPerformingAction)
        {
            // Fetch the revision draft file from SharePoint.
            //var sharePointFile = GetDraftFileDetails(revision);

            // Check the user can access the revision due to security requirements.
            CheckRevisionSecurityRequirements(revision, userPerformingAction);

            // Ensure user is allowed to check out a draft revision.
            var documentPermissionService = _documentPermissionServiceFactory.GetServiceForDocument(revision.Document, userPerformingAction);
            if (documentPermissionService.CanEditDraft(revision.Document) == false)
            {
                throw new UnauthorizedAccessException("File cannot be checked out as user does not have the required permission.");
            }

            // Check out the file.
            //_sharePointFileHandler.CheckOut(sharePointFile);
        }

        /// <summary>
        /// Discards the check out of the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to discard check out.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        public void DraftCheckOutDiscard(Revision revision, User userPerformingAction)
        {
            // Check the draft exists.
            if (DraftExists(revision))
            {
                // Fetch the revision draft file from SharePoint.
                //var sharePointFile = GetDraftFileDetails(revision);

                // Check the user can access the revision due to security requirements.
                CheckRevisionSecurityRequirements(revision, userPerformingAction);

                // Ensure that the file is checked out.
                //var checkedOutUser = GetFileCheckedOutUser(sharePointFile);
                //if (checkedOutUser == null)
                //{
                //    throw new UnauthorizedAccessException("File is not checked out.");
                //}

                // Ensure that the user performing the action has the file checked out.
                //if (checkedOutUser.Id != userPerformingAction.Id)
                //{
                //    throw new UnauthorizedAccessException("File is not checked out to the user attempting to discard the check out.");
                //}

                // Discard the check out.
                //_sharePointFileHandler.CheckOutDiscard(sharePointFile);
            }
        }

        /// <summary>
        /// Force discards the check out of the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to force discard check out.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        public void DraftCheckOutForceDiscard(Revision revision, User userPerformingAction)
        {
            // Check the draft exists.
            if (DraftExists(revision))
            {
                // Fetch the revision draft file from SharePoint.
                //var sharePointFile = GetDraftFileDetails(revision);

                // Check the user can access the revision due to security requirements.
                CheckRevisionSecurityRequirements(revision, userPerformingAction);

                // Ensure that the file is checked out.
                //var checkedOutUser = GetFileCheckedOutUser(sharePointFile);
                //if (checkedOutUser == null)
                //{
                //    throw new UnauthorizedAccessException("File is not checked out.");
                //}

                // Ensure that the user performing the action is allowed to force discard check out.
                if (CanForceDiscardCheckOut(revision, userPerformingAction) == false)
                {
                    throw new UnauthorizedAccessException("File is not associated to the user attempting to discard the check out.");
                }

                // Discard the check out.
                //_sharePointFileHandler.CheckOutDiscard(sharePointFile);
            }
        }

        /// <summary>
        /// Force discards the check out of the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to force discard check out.</param>
        public void DraftCheckOutForceDiscard(Revision revision)
        {
            // Check the draft exists.
            if (DraftExists(revision))
            {
                // Fetch the revision draft file from SharePoint.
                //var sharePointFile = GetDraftFileDetails(revision);

                // Discard the check out.
                //_sharePointFileHandler.CheckOutDiscard(sharePointFile);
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
        /// Gets the <see cref="User"/> that currently has the draft <see cref="Revision"/> checked out.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <returns>The <see cref="User"/> that currently has the draft <see cref="Revision"/> checked out.</returns>
        public User DraftCheckedOutTo(Revision revision)
        {
            var user = default(User);

            // Check the draft exists.
            if (DraftExists(revision))
            {
                // Fetch the revision draft file from SharePoint.
                //var sharePointFile = GetDraftFileDetails(revision);

                // Get the user that has the file checked out.
                //user = GetFileCheckedOutUser(sharePointFile);
            }

            return user;
        }

        /// <summary>
        /// Gets the draft <see cref="Revision"/> file stream.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        /// <returns>The draft <see cref="Revision"/> file stream.</returns>
        public Stream DraftFileStream(Revision revision, User userPerformingAction)
        {
            // Fetch the revision draft file from SharePoint.
            var sharePointFile = GetDraftFileDetails(revision);

            // Check the user can access the revision due to security requirements.
            CheckRevisionSecurityRequirements(revision, userPerformingAction);

            // Ensure user is allowed to view a draft revision.
            var documentPermissionService = _documentPermissionServiceFactory.GetServiceForDocument(revision.Document, userPerformingAction);
            if (documentPermissionService.CanViewDraft(revision.Document) == false)
            {
                throw new UnauthorizedAccessException("File cannot be viewed as user does not have the required permission.");
            }

            // Return the file stream.
            return _sharePointFileHandler.GetStream(sharePointFile);
        }

        /// <summary>
        /// Publishes a draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to publish.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        public void DraftPublish(Revision revision, User userPerformingAction)
        {
            // Fetch the revision draft stream.
            var fileStream = DraftFileStream(revision, userPerformingAction);
            DraftPublish(revision, userPerformingAction, fileStream);
        }

        /// <summary>
        /// Publishes a draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to publish.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        /// <param name="fileStream">Stream to publish to SharePoint.</param>
        /// <param name="syncMetadata">Whether to sync metadata within the file before publishing.</param>
        public void DraftPublish(Revision revision, User userPerformingAction, Stream fileStream, bool syncMetadata = true)
        {
            // Populate the revision published file.
            revision.PublishedFile = new File(revision.DraftFile.Name, revision.DraftFile.Type, revision.DraftFile.Author);

            // Fetch the list to create the published file within.
            //var publishedRevisionList = _sharePointWebService.GetPublishedRevisionList(revision);

            // Create published file within the list and return it.
            //var sharePointFile = _sharePointFileHandler.CreateFile(publishedRevisionList, fileStream, revision.PublishedFile.FullFileName);

            // Enforce content type is set correctly.
            //EnforceDocumentContentType(revision, sharePointFile);

            // Ensure metadata is synced between SharePoint server properties, CMS database (and the file itself if OpenXML based).
            try
            {
                //var revisionStream = sharePointFile.LoadToMemoryStream();
                //var adapterFactory = new AdapterFactory(sharePointFile, revisionStream, _imsHeaderLogoFileService);

                if (syncMetadata)
                {
                    //var metadataSyncFactory = new MetadataSyncFactory(revision, adapterFactory.GetAdapter());
                    //var metadataSync = metadataSyncFactory.GetMetadataSync();
                    //metadataSync.Sync();
                }

                //sharePointFile.SaveBinary(revisionStream);
            }
            catch (MetadataSyncException)
            {
                // Remove the file as we are unable to continue.
                //_sharePointFileHandler.DeleteFile(sharePointFile);

                throw;
            }

            // Check in the published file.
            //_sharePointFileHandler.CheckIn(sharePointFile, "Published.");

            // Does the file convert to PDF?
            //if (sharePointFile.ConvertsToPdf())
            //{
            //    // Wait for conversion to complete.
            //    VerifyPdfConversion(revision);
            //}
        }

        /// <summary>
        /// Resync the metadata associated with a document with the data within the database.
        /// </summary>
        /// <param name="revision">Revision to resync.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        public void DraftResyncMetadata(Revision revision, User userPerformingAction)
        {
            // Ensure user is allowed to update metadata.
            var documentPermissionService = _documentPermissionServiceFactory.GetServiceForDocument(revision.Document, userPerformingAction);
            if (documentPermissionService.CanEditMetadata(revision.Document) == false)
            {
                throw new UnauthorizedAccessException(
                    "File metadata cannot be re-synced as user does not have the required permission.");
            }

            // Check out, then back in, which will force a meta-data sync of any changes made.
            DraftCheckOut(revision, userPerformingAction);
            var fileStream = DraftFileStream(revision, userPerformingAction);
            DraftCheckIn(revision, fileStream, revision.DraftFile.Type, userPerformingAction, "Updated Metadata", true);
        }

        /// <summary>
        /// Gets the published <see cref="Revision"/> file stream.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <param name="revisionFile">The revision <see cref="File"/> to lookup.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        /// <param name="skipPermissionCheck">Whether the additional permission checks can be skipped.</param>
        /// <param name="skipReleasabilityCheck">Whether the additional releaseability checks can be skipped.</param>
        /// <returns>The published <see cref="Revision"/> file stream.</returns>
        public Stream PublishedFileStream(Revision revision, File revisionFile, User userPerformingAction, bool skipPermissionCheck = false, bool skipReleasabilityCheck = false)
        {
            // Fetch the revision published file from SharePoint.
            var sharePointFile = GetPublishedFileDetails(revision, revisionFile);

            if (!skipReleasabilityCheck)
            {
                // Check the user can access the revision due to security requirements.
                CheckRevisionSecurityRequirements(revision, userPerformingAction);
            }

            // Ensure user is allowed to view a published revision.
            if (skipPermissionCheck == false)
            {
                var documentPermissionService = _documentPermissionServiceFactory.GetServiceForDocument(revision.Document, userPerformingAction);
                if (documentPermissionService.HasDocumentPermission(revision.Document, Permission.DocumentsViewPublishedDocuments) == false)
                {
                    throw new UnauthorizedAccessException("File cannot be viewed as user does not have the required permission.");
                }
            }

            // Return the file stream.
            return _sharePointFileHandler.GetStream(sharePointFile);
        }

        /// <summary>
        /// Update the file name for a <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The revision to change the file name for.</param>
        /// <param name="userPerformingAction">The user performing the current action.</param>
        public void UpdateRevisionFileName(Revision revision, User userPerformingAction)
        {
            // Fetch the revision draft file from SharePoint.
            var sharePointFile = GetDraftFileDetails(revision);

            // Check the user can access the revision due to security requirements.
            CheckRevisionSecurityRequirements(revision, userPerformingAction);

            // Update draft revision filename to new document name.
            revision.DraftFile.Name = revision.DocumentName;

            // Update SharePoint file name.
            _sharePointFileHandler.UpdateName(sharePointFile, revision.DraftFile.FullFileName);
        }

        /// <summary>
        /// Method for getting all the <see cref="Revision"/>(s) that are checked out to the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get all the checked out <see cref="Revision"/>(s) for.</param>
        /// <returns>All the <see cref="Revision"/>(s) that are checked out to the <see cref="User"/>.</returns>
        public IEnumerable<Revision> GetAllCheckedOutToUser(User user)
        {
            user.EnsureNotNull(nameof(user));
            var returnResult = new List<Revision>();

            // Get all latest draft revisions.
            var documents = _unitOfWork.GetRepository<Revision>()
                .UnderlyingDbSet()
                .Where(revision =>
                    revision.Status == RevisionStatus.Draft ||
                    revision.Status == RevisionStatus.UnderCollaboration)
                .ToList()
                .Where(revision =>
                    revision.IsLatestRevision &&
                    DraftCheckedOutTo(revision) == user);

            return documents;
        }

        /// <summary>
        /// Moves a draft revision from one meeting to another.
        /// </summary>
        /// <param name="draftRevision">Revision to move.</param>
        /// <param name="targetMeeting">Meeting to move draft revision to.</param>
        /// <param name="userPerformingAction">User performing the move.</param>
        public void MoveDraftRevisionToMeeting(Revision draftRevision, Meeting targetMeeting, User userPerformingAction)
        {
            // Does the draft file exist?
            if (draftRevision.DraftFile != null && DraftExists(draftRevision))
            {
                // Get draft file to mirgate and ensure file is not checked out (cannot move files that are checked out).
                var sharePointDraftFile = GetDraftFileDetails(draftRevision);
                if (sharePointDraftFile.CheckOutType != CheckOutType.None)
                {
                    _sharePointFileHandler.CheckOutDiscard(sharePointDraftFile);
                }

                // Update the meeting and filename associated with the draft within the CMS database.
                draftRevision.Meeting = targetMeeting;
                draftRevision.DraftFile.Name = draftRevision.DocumentName;

                // Get the document owner web where the revision draft file will be located.
                var documentOwnerWeb = _sharePointWebService.GetDocumentOwnerWeb(draftRevision.Document.Originator);

                // Ensure draft list exists to move the file to.
                _sharePointWebService.GetDraftRevisionList(draftRevision);

                // Generate the revision draft file URL.
                //var groupDraftLibraryUrl = SharePointHelper.GetUrlOfString(_sharePointWebService.DraftRevisionListTitle(draftRevision));
                var fileNameUrl = SharePointFilenameValidator.GetValidSharePointFilename(draftRevision.DraftFile.FullFileName);
                //var fileUrl = $"{documentOwnerWeb.ServerRelativeUrl}/{groupDraftLibraryUrl}/{fileNameUrl}";

                // Move the file in SharePoint.
                //_logger.Debug($"Moving {sharePointDraftFile.ServerRelativeUrl} to {fileUrl}");
                //_sharePointFileHandler.MoveFile(sharePointDraftFile, fileUrl);

                // Ensure the metadata within the file itself is up-to-date.
                DraftCheckOut(draftRevision, draftRevision.DraftFile.Author);
                var fileStream = DraftFileStream(draftRevision, draftRevision.DraftFile.Author);
                DraftCheckIn(draftRevision, fileStream, draftRevision.DraftFile.Type, userPerformingAction, "Updated Metadata", true);
            }
            else
            {
                // Still update the meeting within the CMS database.
                draftRevision.Meeting = targetMeeting;
            }
        }

        /// <summary>
        /// Checks whether a <see cref="Revision"/> can be access by a <see cref="User"/> based on the security requirements.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        private static void CheckRevisionSecurityRequirements(Revision revision, User userPerformingAction)
        {
            if (revision.Releasability.ContainsNation(userPerformingAction.Nationality) == false)
            {
                throw new ReleasabilityException($"File cannot be accessed as user does not meet the security requirements. ({revision.Releasability.Id}:{userPerformingAction.Nationality.Id})");
            }
        }

        /// <summary>
        /// Replaces the draft <see cref="Revision"/> on SharePoint.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to replace.</param>
        /// <param name="fileStream">The file <see cref="Stream"/> to store.</param>
        /// <param name="fileType">The <see cref="FileType"/> to store.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        /// <returns>The updated draft <see cref="SharePointFile"/>.</returns>
        private SharePointFile ReplaceDraftFile(Revision revision, Stream fileStream, FileType fileType, User userPerformingAction)
        {
            // Try and fetch the existing file.
            var sharePointFile = GetDraftFileDetails(revision);

            // Check the file is currently checked out to the user.
            var checkedOutUser = GetFileCheckedOutUser(sharePointFile);
            if (checkedOutUser == null || checkedOutUser.Id != userPerformingAction.Id)
            {
                throw new UnauthorizedAccessException("File is not checked out to the user attempting to check in the file.");
            }

            // Check the file type is expected.
            if (revision.DraftFile.Type != fileType)
            {
                throw new InvalidFileTypeException($"Not expected file type (Expected: .{revision.DraftFile.Type.Extension})");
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
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        /// <returns>The created draft <see cref="SharePointFile"/>.</returns>
        private SharePointFile CreateDraftFile(Revision revision, Stream fileStream, FileType fileType, User userPerformingAction)
        {
            // Populate the revision draft file.
            revision.DraftFile = new File(revision.DocumentName, fileType, userPerformingAction);

            // Fetch the list to create the draft file within.
            var draftRevisionList = _sharePointWebService.GetDraftRevisionList(revision);

            // Create draft file within the list and return it.
            return _sharePointFileHandler.CreateFile(draftRevisionList, fileStream, revision.DraftFile.FullFileName);
        }

        /// <summary>
        /// Gets whether a <see cref="User"/> can force discards the check out of the draft <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to force discard check out.</param>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        /// <returns>Whether a <see cref="User"/> can force discards the check out of the draft <see cref="Revision"/>.</returns>
        private bool CanForceDiscardCheckOut(Revision revision, User userPerformingAction)
        {
            var returnValue = false;

            // Ensure that the revision has an active collaboration.
            if (revision.ActiveCollaboration != null)
            {
                if (revision.Document is CapabilityTeamDocument)
                {
                    var group = revision.Document.Group;

                    // Check the user is associated group and document owner.
                    if (revision.Document.Group.IsActive(userPerformingAction)
                        && revision.Document.Originator.Id == userPerformingAction.GetDocumentOwner(group).Id)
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
        /// Gets the <see cref="User"/> that has the <see cref="SharePointFile"/> checked out.
        /// </summary>
        /// <param name="file">The <see cref="SharePointFile"/> to lookup.</param>
        /// <returns>The <see cref="User"/> that has the <see cref="SharePointFile"/> checked out, or return null when checked out.</returns>
        private User GetFileCheckedOutUser(SharePointFile file)
        {
            var user = default(User);

            // Fetch the checked out user.
            var checkedOutUser = _sharePointFileHandler.GetCheckedOutUser(file);
            if (checkedOutUser != null)
            {
                // Match against the CMS user details.
                user = _unitOfWork.GetRepository<User>().GetByUsername(checkedOutUser.UserId.NameId);
            }

            return user;
        }

        /// <summary>
        /// Gets the <see cref="Revision"/> draft file.
        /// </summary>
        /// <param name="revision"><see cref="Revision"/> to lookup.</param>
        /// <returns>The <see cref="Revision"/> draft file.</returns>
        private SharePointFile GetDraftFileDetails(Revision revision)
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

            // Generate the revision draft file URL.
            var groupDraftLibraryUrl = SharePointHelper.GetUrlOfString(_sharePointWebService.DraftRevisionListTitle(revision));
            var fileNameUrl = SharePointFilenameValidator.GetValidSharePointFilename(revision.DraftFile.FullFileName);
            var fileUrl = $"{documentOwnerWeb.ServerRelativeUrl}/{groupDraftLibraryUrl}/{fileNameUrl}";
            _logger.Debug($"Generated revision draft file URL: {fileUrl}");

            // Fetch the revision draft file.
            return _sharePointFileHandler.GetDetails(documentOwnerWeb, fileUrl);
        }

        /// <summary>
        /// Gets the <see cref="Revision"/> published file.
        /// </summary>
        /// <param name="revision"><see cref="Revision"/> to lookup.</param>
        /// <param name="revisionFile">The revision <see cref="File"/> to lookup.</param>
        /// <returns>The <see cref="Revision"/> published file.</returns>
        private SharePointFile GetPublishedFileDetails(Revision revision, File revisionFile)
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
            //var groupWeb = _sharePointWebService.GetGroupWeb(revision.Document.Group);

            // Generate the revision published file URL.
            var groupPublishedLibraryUrl = SharePointHelper.GetUrlOfString(_sharePointWebService.PublishedRevisionListTitle(revision));
            var fileNameUrl = SharePointFilenameValidator.GetValidSharePointFilename(revisionFile.FullFileName);
            //var fileUrl = $"{groupWeb.ServerRelativeUrl}/{groupPublishedLibraryUrl}/{fileNameUrl}";
            //_logger.Debug($"Generated revision published file URL: {fileUrl}");

            // Fetch the revision published file.
            var fileDetails = default(SharePointFile);

            // Try to load the file details from SharePoint.
            //try
            //{
            //    fileDetails = _sharePointFileHandler.GetDetails(groupWeb, fileUrl);
            //}
            //catch (ServerException exception)
            //{
            //    // If file is not found throw as a more specific exception.
            //    if (exception.ServerErrorCode == SharePointErrorCode.FileNotFound)
            //    {
            //        throw new RevisionFileNotFoundException($"Revision {revision.Id} could not be found at SharePoint URL {fileUrl}");
            //    }

            //    // Unexpected error; re-throw.
            //    throw;
            //}

            return fileDetails;
        }

        /// <summary>
        /// Ensures the correct <see cref="DocumentRevisionContentTypeIds"/> is set on the SharePoint file.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to use.</param>
        /// <param name="file">The <see cref="SharePointFile"/> to update.</param>
        private void EnforceDocumentContentType(Revision revision, SharePointFile file)
        {
            // Calculate the document content type from the revision document.
            var contentTypeId = string.Empty;

            switch (revision.Document.Type.Name)
            {
                case DocumentTypeRepository.WorkingPaper:
                    contentTypeId = DocumentRevisionContentTypeIds.WorkingPaper;
                    break;
                case DocumentTypeRepository.InformationPaper:
                    contentTypeId = DocumentRevisionContentTypeIds.InformationPaper;
                    break;
                case DocumentTypeRepository.CommentSheet:
                    contentTypeId = DocumentRevisionContentTypeIds.CommentSheet;
                    break;
                case DocumentTypeRepository.GeneralDocument:
                    contentTypeId = DocumentRevisionContentTypeIds.DocumentPaper;
                    break;
                case DocumentTypeRepository.Presentation:
                    contentTypeId = DocumentRevisionContentTypeIds.Presentation;
                    break;
                case DocumentTypeRepository.ChangeProposal:
                    contentTypeId = DocumentRevisionContentTypeIds.ChangeProposal;
                    break;
                case DocumentTypeRepository.Ac322Document:
                    contentTypeId = DgwmRevisionContentTypeIds.Ac322Document;
                    break;
                case DocumentTypeRepository.ActionSheet:
                    contentTypeId = DgwmRevisionContentTypeIds.ActionSheet;
                    break;
                case DocumentTypeRepository.McmDocument:
                    contentTypeId = DgwmRevisionContentTypeIds.McmDocument;
                    break;
                case DocumentTypeRepository.ImswmDocument:
                    contentTypeId = DgwmRevisionContentTypeIds.ImswmDocument;
                    break;
                case DocumentTypeRepository.ImsmDocument:
                    contentTypeId = DgwmRevisionContentTypeIds.ImsmDocument;
                    break;
                case DocumentTypeRepository.Nhqc3sDocument:
                    contentTypeId = DgwmRevisionContentTypeIds.Nhqc3sDocument;
                    break;
                case DocumentTypeRepository.ImstamDocument:
                    contentTypeId = DgwmRevisionContentTypeIds.ImstamDocument;
                    break;
                default:
                    throw new NotImplementedException("Document type is not implemented.");
            }

            // Set the document content type as required.
            _sharePointFileHandler.SetContentType(file, contentTypeId);
        }

        /// <summary>
        /// Waits until a published <see cref="Revision"/> has been converted to PDF, or timed-out.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        private void VerifyPdfConversion(Revision revision)
        {
            // Compute the PDF file we are trying to file.
            var pdfFileType = _unitOfWork.GetRepository<FileType>().GetPdf();
            var pdfFileName = SharePointFilenameValidator.GetValidSharePointFilename($"{revision.PublishedFile.Name}.{pdfFileType.Extension}");

            // Time (seconds) to wait before the PDF conversion is considered to have failed.
            const int pdfConversionTimeout = 300;

            // Time (milliseconds) to wait before polling SharePoint to see if the PDF file exists yet.
            const int pdfConversionCheckInterval = 2000;

            // Calculate when we should stop waiting for the conversion.
            var timeoutAfter = DateTime.Now.AddSeconds(pdfConversionTimeout);

            // Keep checking whether the file has converted or until the timeout has been passed.
            var conversionComplete = false;
            while (conversionComplete == false && timeoutAfter > DateTime.Now)
            {
                // Wait before we check to give the server a chance.
                Thread.Sleep(pdfConversionCheckInterval);

                // Fetch the list the published file is located.
                var publishedRevisionList = _sharePointWebService.GetPublishedRevisionList(revision);

                // Does the files list contains the converted PDF?
                conversionComplete = publishedRevisionList.RootFolder.Files.Any(file => file.Name == pdfFileName);
            }

            // Has the conversion completed?
            if (conversionComplete)
            {
                // Move current published file (non-PDF) to the original property.
                revision.PublishedOriginalFile = revision.PublishedFile;

                // Set published file to the newly made PDF file.
                revision.PublishedFile = new File(revision.PublishedOriginalFile.Name, pdfFileType, revision.PublishedOriginalFile.Author);
            }
            else
            {
                // We've timed out! Log this but continue without PDF as a published file.
                _logger.Error($"PDF conversion timed out for revision ID: {revision.Id}.");
            }
        }

        /// <summary>
        /// Deletes any associated <see cref="DocumentCollaboration"/>s of a <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to delete associated <see cref="DocumentCollaboration"/>s from.</param>
        private void DeleteAssociatedCollaborations(Revision revision)
        {
            foreach (var collaboration in revision.Collaborations.ToList())
            {
                // Remove any associated collaborators.
                foreach (var collaborator in collaboration.Collaborators.ToList())
                {
                    _unitOfWork.GetRepository<Collaborator>().Delete(collaborator.Id);
                }

                // Remove any collaborator messages.
                foreach (var collaborationMessage in collaboration.CollaborationMessages.ToList())
                {
                    _unitOfWork.GetRepository<CollaborationMessage>().Delete(collaborationMessage.Id);
                }

                _unitOfWork.GetRepository<DocumentCollaboration>().Delete(collaboration.Id);
            }
        }

        /// <summary>
        /// Deletes any associated attachments of a <see cref="Document"/>.
        /// </summary>
        /// <param name="documentId">The <see cref="Document"/> to delete associated attachments from.</param>
        private void DeleteAssociatedAttachments(int documentId)
        {
            // Delete any references.
            var documentReferences = _unitOfWork.GetRepository<Ac322DocumentReference>()
                                        .UnderlyingDbSet()
                                        .Where(attachment => attachment.Ac322Document.Id == documentId)
                                        .ToList();
            foreach (var documentReference in documentReferences)
            {
                _unitOfWork.GetRepository<Ac322DocumentReference>().Delete(documentReference.Id);
            }

            // Delete any annexes.
            var documentAnnexes = _unitOfWork.GetRepository<Ac322DocumentAnnex>()
                                        .UnderlyingDbSet()
                                        .Where(attachment => attachment.Ac322Document.Id == documentId)
                                        .ToList();
            foreach (var documentAnnex in documentAnnexes)
            {
                _unitOfWork.GetRepository<Ac322DocumentAnnex>().Delete(documentAnnex.Id);
            }

            // Delete any enclosures.
            var documentEnclosures = _unitOfWork.GetRepository<Ac322DocumentEnclosure>()
                                        .UnderlyingDbSet()
                                        .Where(attachment => attachment.Ac322Document.Id == documentId)
                                        .ToList();
            foreach (var documentEnclosure in documentEnclosures)
            {
                _unitOfWork.GetRepository<Ac322DocumentEnclosure>().Delete(documentEnclosure.Id);
            }
        }

        /// <summary>
        /// Method for deleting associated <see cref="ImsDocumentViewConfiguration"/> of a <see cref="Document"/>.
        /// </summary>
        /// <param name="document">The <see cref="Document"/> to delete associated <see cref="ImsDocumentViewConfiguration"/> for.</param>
        private void DeleteAssociatedViewConfiguration(Document document)
        {
            // Get associated ImsDocument object
            var imsDocument = document as ImsDocument;

            // Get associated document view configuration from the database
            if (imsDocument != null)
            {
                var viewConfiguration = _imsDocumentViewConfigurationService.GetConfiguration(imsDocument);

                // Delete associated document view configuration from the database
                if (viewConfiguration != null)
                {
                    _unitOfWork.GetRepository<ImsDocumentViewConfiguration>().Delete(viewConfiguration.Id);
                }
            }
        }
    }
}
