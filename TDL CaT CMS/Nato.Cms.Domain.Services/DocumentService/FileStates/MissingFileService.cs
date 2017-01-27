using System;
using System.Web;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.SharePointServices;

namespace Nato.Cms.Domain.Services.DocumentService.FileStates
{
    /// <summary>
    /// Service for working with missing files between the CMS and SharePoint.
    /// </summary>
    public class MissingFileService : IMissingFileService
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Service to use when working with SharePoint <see cref="Microsoft.SharePoint.Client.Web"/>s.
        /// </summary>
        private readonly ISharePointWebService _sharePointWebService;

        /// <summary>
        /// Service to use when working with <see cref="Document"/>.
        /// </summary>
        private readonly DocumentsService _documentsService;

        /// <summary>
        /// Service to use when working with <see cref="Revision"/>.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MissingFileService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="sharePointWebService">
        /// Service to use when working with SharePoint <see cref="Microsoft.SharePoint.Client.Web"/>s.
        /// </param>
        /// <param name="documentsService">Service to use when working with <see cref="Document"/>.</param>
        /// <param name="documentRevisionService">Service to use when working with <see cref="Revision"/>.</param>
        public MissingFileService(
            UnitOfWork unitOfWork,
            ISharePointWebService sharePointWebService,
            DocumentsService documentsService,
            IDocumentRevisionService documentRevisionService)
        {
            _unitOfWork = unitOfWork;
            _sharePointWebService = sharePointWebService;
            _documentsService = documentsService;
            _documentRevisionService = documentRevisionService;
        }

        /// <summary>
        /// Finds missing files for <see cref="Revision"/>s that belong to a <see cref="Group"/>.
        /// </summary>
        /// <param name="group"><see cref="Group"/> to find missing files in.</param>
        /// <returns>Model containing results of the missing file search.</returns>
        public MissingFileStates GetMissingFileStates(Group group)
        {
            var missingFileBuilder = new MissingFileStatesBuilder(_unitOfWork, _sharePointWebService);

            return missingFileBuilder
                .SetGroup(group)
                .Build();
        }

        /// <summary>
        /// Provides a file to use as a missing file.
        /// </summary>
        /// <param name="revision">Revision containing a missing file.</param>
        /// <param name="uploadedFile">File to use for the missing file.</param>
        /// <param name="user">User uploading the missing file.</param>
        public void ProvideMissingFile(Revision revision, HttpPostedFileBase uploadedFile, User user)
        {
            // Check that the uploaded file is a valid file for the CMS.
            _documentsService.CheckUploadedFile(uploadedFile);
            var fileType = _unitOfWork.GetRepository<FileType>().GetFileTypeFromFileName(uploadedFile.FileName);

            // Check in the draft file provided.
            _documentRevisionService.DraftCheckIn(
                revision,
                uploadedFile.InputStream,
                fileType,
                user,
                "Missing file check-in.");

            if (revision.Status == RevisionStatus.Approved)
            {
                // Document is approved, publish the draft that has just been uploaded.
                _documentRevisionService.DraftPublish(revision, user);
            }

            // Update the database.
            _unitOfWork.GetRepository<Revision>().Save(revision);
        }
    }
}
