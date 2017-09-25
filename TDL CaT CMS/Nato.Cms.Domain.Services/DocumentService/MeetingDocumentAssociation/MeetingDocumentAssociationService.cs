using System;
using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.DocumentService.MeetingDocumentAssociation.Models;
using Nato.Cms.Domain.Services.DocumentService.NumberGeneration;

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
            var documentId = AssociatePaperFromType(documentDetails);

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

            // Create non-templated document.
            var documentId = AssociateChangeProposal(documentDetails);

            var changeProposal = _unitOfWork.GetRepository<ChangeProposal>().Get(documentId);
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
        /// Associates a new <see cref="Paper"/>.
        /// </summary>
        /// <param name="newDocumentDetails">Details of the document.</param>
        /// <returns>Id of the new paper created</returns>
        /// <remarks>No SharePoint document is created.</remarks>
        public int AssociatePaper(PaperDocumentAssociationModel newDocumentDetails)
        {
            var paper = BuildPaperAssociationDomainModel(newDocumentDetails);
            _documentService.ValidateDocumentNumberBase(paper);

            _unitOfWork.GetRepository<Paper>().Save(paper);

            return paper.Id;
        }

        /// <summary>
        /// Associates a new <see cref="ChangeProposal"/>.
        /// </summary>
        /// <param name="newDocumentDetails">Details of the document.</param>
        /// <returns>Id of the new <see cref="ChangeProposal"/> created.</returns>
        private int AssociateChangeProposal(ChangeProposalDocumentAssociationModel newDocumentDetails)
        {
            var changeProposal = BuildChangeProposalAssociationDomainModel(newDocumentDetails);
            _documentService.ValidateDocumentNumberBase(changeProposal);

            _unitOfWork.GetRepository<ChangeProposal>().Save(changeProposal);

            return changeProposal.Id;
        }

        /// <summary>
        /// Builds domain model for a <see cref="Paper"/> that is being associated.
        /// </summary>
        /// <param name="documentDetails">The details of the document to construct.</param>
        /// <returns>New <see cref="Paper"/> .</returns>
        private Paper BuildPaperAssociationDomainModel(PaperDocumentAssociationModel documentDetails)
        {
            var documentNumber = CreatePaperAssociationNumber(documentDetails);

            var informationPaper = new Paper(documentNumber, documentDetails.Author.GetParticipatingEntity(), documentDetails.PaperDocumentType, documentDetails.Meeting.Group)
            {
                Title = documentDetails.Title
            };
            informationPaper.NewRevision(
                documentDetails.Meeting,
                documentDetails.Classification,
                documentDetails.Releasability);

            return informationPaper;
        }

        /// <summary>
        /// Builds domain model for a <see cref="ChangeProposal"/> that is being associated.
        /// </summary>
        /// <param name="documentDetails">The details of the document to construct.</param>
        /// <returns>New <see cref="ChangeProposal"/>.</returns>
        private ChangeProposal BuildChangeProposalAssociationDomainModel(ChangeProposalDocumentAssociationModel documentDetails)
        {
            var changeProposalType = _unitOfWork.GetRepository<CapabilityTeamDocumentType>().GetChangeProposalType();
            var numberGenerator = CreateChangeProposalAssociationNumberGenerator(documentDetails);
            var longNumber = numberGenerator.GetNumber();
            var number = documentDetails.SelectedSequenceNumber.HasValue
                ? documentDetails.SelectedSequenceNumber.Value
                : numberGenerator.GetNextChangeProposalNumber();

            var changeProposal = new ChangeProposal(
                numberGenerator.GetNumber(),
                documentDetails.Author.GetParticipatingEntity(),
                documentDetails.ConfigurationItem,
                number,
                changeProposalType,
                documentDetails.Meeting.Group);

            changeProposal.NewRevision(
                documentDetails.Meeting,
                documentDetails.Classification,
                documentDetails.Releasability);

            changeProposal.CoordinatedImplementationRequired = documentDetails.CoordinatedImplementation;
            changeProposal.NatoEffectiveDate = documentDetails.Ned;
            changeProposal.TargetEdition = documentDetails.TargetEdition;
            changeProposal.Title = documentDetails.Title;

            if (documentDetails.ChangeProposalType == ChangeProposalType.MultiLink)
            {
                if (documentDetails.MultiDocumentGroup != null)
                {
                    changeProposal.ChangeProposalGroup = documentDetails.MultiDocumentGroup;
                }
                else
                {
                    var nextDocumentGroupNumber =
                        numberGenerator.GetNextMultiLinkNumber();
                    var newDocumentGroup = new MultiDocumentGroup(
                        documentDetails.Meeting.Group,
                        nextDocumentGroupNumber);
                    changeProposal.ChangeProposalGroup = newDocumentGroup;
                }
            }

            return changeProposal;
        }

        /// <summary>
        /// Creates a new <see cref="ChangeProposal"/> document number generator.
        /// </summary>
        /// <param name="documentDetails">Details to associate the <see cref="ChangeProposal"/> with.</param>
        /// <returns>Document number generator for the <see cref="ChangeProposal"/>.</returns>
        private ChangeProposalNumberGenerator CreateChangeProposalAssociationNumberGenerator(ChangeProposalDocumentAssociationModel documentDetails)
        {
            var numberGenerator = new ChangeProposalNumberGenerator(_unitOfWork);
            var changeProposalLongNumber = numberGenerator
                .SetChangeProposalType(documentDetails.ChangeProposalType)
                .SetConfigurationItem(documentDetails.ConfigurationItem)
                .SetMultiDocumentGroup(documentDetails.MultiDocumentGroup)
                .SetMeeting(documentDetails.Meeting)
                .SetOriginator(documentDetails.Author.GetParticipatingEntity())
                .SetSequenceNumber(documentDetails.SelectedSequenceNumber)
                .GetNumber();

            return numberGenerator;
        }

        /// <summary>
        /// Create a <see cref="Paper"/> document from its <see cref="DocumentType"/>.
        /// </summary>
        /// <param name="documentDetails">Document Details to construct the <see cref="Paper"/> from.</param>
        /// <returns><see cref="Paper"/> document, constructed from its <see cref="DocumentType"/>.</returns>
        private int AssociatePaperFromType(PaperDocumentAssociationModel documentDetails)
        {
            var id = default(int);
            switch (documentDetails.PaperDocumentType.Name)
            {
                case DocumentTypeRepository.WorkingPaper:
                case DocumentTypeRepository.InformationPaper:
                case DocumentTypeRepository.Presentation:
                    id = AssociatePaper(documentDetails);
                    break;
                default:
                    throw new InvalidDocumentTypeException("Document type is not a Paper.");
            }

            return id;
        }

        /// <summary>
        /// Creates a new document number for the specified paper type.
        /// </summary>
        /// <param name="details">Details to associate the paper with.</param>
        /// <returns>Document number</returns>
        private string CreatePaperAssociationNumber(PaperDocumentAssociationModel details)
        {
            var paperNumberGenerator = new PaperNumberGenerator(_unitOfWork);

            paperNumberGenerator.SetPaperType(details.PaperDocumentType)
                .SetOriginator(details.Author.GetParticipatingEntity())
                .SetMeeting(details.Meeting)
                .SetSequenceNumber(details.SelectedSequenceNumber);

            return paperNumberGenerator.GetNumber();
        }
    }
}
