using System;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;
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
        /// Document loader for loading SharePoint files.
        /// </summary>
        private readonly DocumentLoader _documentLoader;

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

            _documentLoader = new DocumentLoader(_sharePointContext, _unitOfWork, _logger);
        }

        /// <summary>
        /// Gets the <see cref="CmsUser"/> that currently has the draft <see cref="Revision"/> checked out.
        /// </summary>
        /// <param name="revision"><see cref="Revision"/> to lookup.</param>
        /// <returns><see cref="CmsUser"/> that currently has the draft <see cref="Revision"/> checked out.</returns>
        public CmsUser DraftCheckedOutTo(Revision revision)
        {
            var user = default(CmsUser);

            try
            {
                // Fetch the revision draft file from SharePoint.
                var sharePointFile = GetDraftFile(revision);

                // Check whether the file is checked out.
                if (FileIsCheckedOut(sharePointFile))
                {
                    _logger.Trace("SP file is checked out. Getting user with checkout...");

                    // Fetch the checked out user.
                    var checkedOutUser = sharePointFile.CheckedOutByUser;
                    _sharePointContext.Load(checkedOutUser);
                    _sharePointContext.ExecuteQuery();

                    _logger.Trace($"Checked out user is: {checkedOutUser.LoginName} | Email: {checkedOutUser.UserId.NameId}");

                    // Fetch the checked out CMS user details to return.
                    user = _unitOfWork.GetRepository<CmsUser>().GetByUsername(checkedOutUser.UserId.NameId);
                }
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
        /// Retrieve the draft SharePoint file check out status for a revision.
        /// </summary>
        /// <param name="revision">Revision to retrieve file status for.</param>
        /// <returns>The draft SharePoint file check out status for the provided revision.</returns>
        public DraftSharePointFileStatus GetDraftCheckOutStatus(Revision revision)
        {
            var status = DraftSharePointFileStatus.CheckedIn;
            try
            {
                var sharePointFile = _documentLoader.GetRevisionDraftSharePointFile(revision);
                if (FileIsCheckedOut(sharePointFile))
                {
                    status = DraftSharePointFileStatus.CheckedOut;
                }
            }
            catch (ServerException exception)
            {
                if (exception.ServerErrorCode == SharePointErrorCode.FileNotFound)
                {
                    status = DraftSharePointFileStatus.FileNotFound;
                }
                else
                {
                    throw;
                }
            }

            return status;
        }

        /// <summary>
        /// Return a boolean value indicating whether the provided SharePoint file is checked out.
        /// </summary>
        /// <param name="file">File to determine whether is checked out.</param>
        /// <returns>Boolean value as to whether the provided SharePoint file is checked out.</returns>
        private bool FileIsCheckedOut(SharePointFile file)
        {
            return file.CheckOutType != CheckOutType.None;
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

            // Generate the revision draft file
            var serverRelativeUrl = _sharePointWebService.GetServerRelativeUrl(documentOwnerWeb);
            var groupDraftLibraryUrl = SharePointHelper.GetUrlOfString(SharePointDraftCreator.GetDraftListTitle(revision));
            var fileNameUrl = SharePointFilenameValidator.GetValidSharePointFilename(revision.DraftFile.FullFileName);
            var fileUrl = $"{documentOwnerWeb.ServerRelativeUrl}/{groupDraftLibraryUrl}/{fileNameUrl}";
            _logger.Debug($"Generated revision draft file URL: {fileUrl}");

            // Return the revision draft file.
            var revisionDraftFile = documentOwnerWeb.GetFileByServerRelativeUrl(fileUrl);
            return revisionDraftFile;
        }

    }
}
