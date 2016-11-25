using System;
using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.DocumentService.MeetingDocumentAssociation.Models;
using Nato.Cms.Domain.Services.DocumentService.Models;
using CmsUser = Nato.Cms.Domain.Models.User;

namespace Nato.Cms.Domain.Services.DocumentService.MeetingDocumentAssociation
{
    /// <summary>
    /// Service for association of <see cref="Document"/> entities to a <see cref="Meeting"/>.
    /// </summary>
    public class MeetingDocumentAssociationService
    {
        /// <summary>
        /// Document service for interaction with documents.
        /// </summary>
        private readonly DocumentsService _documentService;

        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// SharePoint context for interaction with SharePoint.
        /// </summary>
        private readonly ClientContext _sharePointContext;

        /// <summary>
        /// Document Revision service for interaction with document revisions.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingDocumentAssociationService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="documentService">Document service for interaction with documents.</param>
        /// <param name="documentRevisionService">Document revision service for interaction with revisions for a document.</param>
        /// <param name="clientContext">SharePoint context for interaction with SharePoint.</param>
        public MeetingDocumentAssociationService(
            UnitOfWork unitOfWork,
            DocumentsService documentService,
            IDocumentRevisionService documentRevisionService,
            ClientContext clientContext)
        {
            unitOfWork.EnsureNotNull(nameof(unitOfWork));
            documentService.EnsureNotNull(nameof(documentService));
            clientContext.EnsureNotNull(nameof(clientContext));
            documentRevisionService.EnsureNotNull(nameof(documentRevisionService));

            _unitOfWork = unitOfWork;
            _documentService = documentService;
            _sharePointContext = clientContext;
            _documentRevisionService = documentRevisionService;
        }

        /// <summary>
        /// Associate a <see cref="Paper"/> document.
        /// </summary>
        /// <param name="documentDetails">The document details for the Paper.</param>
        /// <returns>Id of the document created.</returns>
        public Paper AssociatePaperDocument(PaperDocumentAssociationModel documentDetails)
        {
            // Validate the file is of the correct extension.
            _documentService.CheckUploadedFile(documentDetails.UploadedFile);

            // Create non-templated document.
            var documentId = CreatePaper(documentDetails);

            // Check-in the document as draft.
            var document = _unitOfWork.GetRepository<Paper>().Get(documentId);
            var fileType = _unitOfWork.GetRepository<FileType>().GetFileTypeFromFileName(documentDetails.UploadedFile.FileName);
            _documentRevisionService.DraftCheckIn(
                document.Draft,
                documentDetails.UploadedFile.InputStream,
                fileType,
                documentDetails.Author,
                "Association to Meeting");
            _unitOfWork.GetRepository<Revision>().Save(document.Draft);

            // Publish document.
            var revision = _unitOfWork.GetRepository<Revision>().Get(document.Draft.Id);
            _documentRevisionService.DraftPublish(revision, documentDetails.Author);
            document.Draft.SetToApproved(DateTime.UtcNow);
            _unitOfWork.GetRepository<Revision>().Save(revision);

            return document;
        }

        /// <summary>
        /// Associates a <see cref="ChangeProposal"/> document.
        /// </summary>
        /// <param name="documentDetails">The document details for a Change Proposal.</param>
        /// <returns>Id of the document created.</returns>
        public ChangeProposal AssociateChangeProposalDocument(ChangeProposalDocumentAssociationModel documentDetails)
        {
            // Validate the file is of the correct extension.
            _documentService.CheckUploadedFile(documentDetails.UploadedFile);

            var changeProposal = _documentService.GenerateChangeProposal(documentDetails);
            var fileType = _unitOfWork.GetRepository<FileType>().GetFileTypeFromFileName(documentDetails.UploadedFile.FileName);

            // Check In Change Proposal as draft.
            _documentRevisionService.DraftCheckIn(
                 changeProposal.Draft,
                 documentDetails.UploadedFile.InputStream,
                 fileType,
                 documentDetails.Author,
                 "Association to Meeting");
            _unitOfWork.GetRepository<Revision>().Save(changeProposal.Draft);

            // Publish document.
            var revision = _unitOfWork.GetRepository<Revision>().Get(changeProposal.Draft.Id);
            _documentRevisionService.DraftPublish(revision, documentDetails.Author);
            changeProposal.Draft.SetToApproved(DateTime.UtcNow);
            _unitOfWork.GetRepository<Revision>().Save(revision);

            return changeProposal;
        }

        /// <summary>
        /// Create a <see cref="Paper"/> document from its <see cref="DocumentType"/>.
        /// </summary>
        /// <param name="documentDetails">Document Details to construct the <see cref="Paper"/> from.</param>
        /// <returns><see cref="Paper"/> document, constructed from its <see cref="DocumentType"/>.</returns>
        private int CreatePaper(PaperDocumentAssociationModel documentDetails)
        {
            var id = default(int);
            switch (documentDetails.PaperDocumentType.Name)
            {
                case DocumentTypeRepository.WorkingPaper:
                    id = _documentService.CreateNewWorkingPaper(documentDetails);
                    break;
                case DocumentTypeRepository.InformationPaper:
                    id = _documentService.CreateNewInformationPaper(documentDetails);
                    break;
                case DocumentTypeRepository.Presentation:
                    id = _documentService.CreateNewPresentation(documentDetails);
                    break;
                default:
                    throw new InvalidDocumentTypeException("Document type is not a Paper.");
            }

            return id;
        }
    }
}
