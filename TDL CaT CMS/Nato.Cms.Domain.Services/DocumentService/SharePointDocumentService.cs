using System;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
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
            _documentLoader = new DocumentLoader(_sharePointContext, _unitOfWork, _logger);
        }

        /// <summary>
        /// Return the user that currently has the revision checked out, if at all.
        /// </summary>
        /// <param name="revision">Revision to determine the user that has it checked out.</param>
        /// <returns>User that currently has the revision checked out, if at all.</returns>
        public CmsUser GetCheckedOutToUser(Revision revision)
        {
            var user = default(CmsUser);
            if (revision.DraftFile != null)
            {
                try
                {
                    var sharePointFile = _documentLoader.GetRevisionDraftSharePointFile(revision);
                    if (FileIsCheckedOut(sharePointFile))
                    {
                        _logger.Trace("SP file is checked out. Getting user with checkout...");

                        var checkedOutUser = sharePointFile.CheckedOutByUser;
                        _sharePointContext.Load(checkedOutUser);
                        _sharePointContext.ExecuteQuery();

                        _logger.Trace($"Checked out user is: {checkedOutUser.LoginName} | Email: {checkedOutUser.UserId.NameId}");

                        user = _unitOfWork.GetRepository<CmsUser>()
                            .GetByUsername(checkedOutUser.UserId.NameId);
                    }
                }
                catch (ServerException exception)
                {
                    if (exception.ServerErrorCode != SharePointErrorCode.FileNotFound)
                    {
                        throw;
                    }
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
    }
}
