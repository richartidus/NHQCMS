using System;
using System.IO;
using System.Linq;
using System.Web;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.DocumentService.Models;
using Nato.Cms.Domain.Services.DocumentService.Models.IMS;
using Nato.Cms.Domain.Services.DocumentService.NumberGeneration;
using Nato.Cms.Domain.Services.DocumentService.TemplateCreators;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.GroupLogoService;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint.ContentTypes;
using Group = Nato.Cms.Domain.Models.Group;
using User = Nato.Cms.Domain.Models.User;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Service for documents
    /// </summary>
    public class DocumentsService
    {
        /// <summary>
        /// Service to use when working with group logos.
        /// </summary>
        private readonly IGroupLogoService _groupLogoService;

        /// <summary>
        /// Service to use when working with IMS header logos.
        /// </summary>
        private readonly IImsHeaderLogoFileService _imsHeaderLogoService;

        /// <summary>
        /// Logger used by the service.
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// Data store this service will use.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Document revision service.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Service for interaction with <see cref="Releasability"/> entities.
        /// </summary>
        private readonly IReleasabilityService _releasabilityService;

        /// <summary>
        /// Document model the service is currently working on.
        /// </summary>
        private DocumentModel _documentModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentsService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Data store this service will use</param>
        /// <param name="logger">Logger this service will use</param>
        /// <param name="imsHeaderLogoService">Service to use when working with IMS header logos.</param>
        /// <param name="groupLogoService">Service to use when working with group logos.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        /// <param name="releasabilityService">Service for interaction with <see cref="Releasability"/> entities.</param>
        public DocumentsService(
            UnitOfWork unitOfWork,
            ILogger logger,
            IImsHeaderLogoFileService imsHeaderLogoService,
            IGroupLogoService groupLogoService,
            IDocumentRevisionService documentRevisionService,
            IReleasabilityService releasabilityService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _imsHeaderLogoService = imsHeaderLogoService;
            _groupLogoService = groupLogoService;
            _documentRevisionService = documentRevisionService;
            _releasabilityService = releasabilityService;
        }

        /// <summary>
        /// Generates a new information paper.
        /// </summary>
        /// <param name="newDocumentDetails">Details of the document to create.</param>
        /// <param name="sharePointContext">Context to use when communicating to SharePoint.</param>
        /// <returns>ID of the generated document.</returns>
        public int GenerateNewInformationPaper(DocumentModel newDocumentDetails, ClientContext sharePointContext)
        {
            Validate(newDocumentDetails.Classification, newDocumentDetails.Releasability);

            if (newDocumentDetails.Classification.Name == Classification.PublicName)
            {
                newDocumentDetails.Releasability = GetNoneReleasability();
            }

            var informationPaperType = GetRepository<PaperDocumentType>().GetInformationPaperType();

            var targetContentType = DocumentRevisionContentTypeIds.InformationPaper;
            if (newDocumentDetails.TemplateType == TemplateType.Spreadsheet)
            {
                targetContentType = DocumentRevisionContentTypeIds.InformationPaperSpreadsheet;
            }

            return GenerateNewPaper(informationPaperType, newDocumentDetails, sharePointContext, targetContentType);
        }

        /// <summary>
        /// Generates a new <see cref="GeneralDocument"/>.
        /// </summary>
        /// <param name="newDocumentDetails">The details of the document to create.</param>
        /// <param name="sharePointContext">Context to use when communicating to SharePoint.</param>
        /// <returns>Id of the generated document.</returns>
        public int GenerateNewGeneralDocument(NewGeneralDocumentModel newDocumentDetails, ClientContext sharePointContext)
        {
            Validate(newDocumentDetails.Classification, newDocumentDetails.Releasability);

            if (newDocumentDetails.Classification.Name == Classification.PublicName)
            {
                newDocumentDetails.Releasability = GetNoneReleasability();
            }

            var targetContentType = DocumentRevisionContentTypeIds.DocumentPaper;

            return GenerateNewGeneralDocument(newDocumentDetails, sharePointContext, targetContentType);
        }

        /// <summary>
        /// Creates a new working paper
        /// </summary>
        /// <param name="newDocumentDetails">Details of the document</param>
        /// <returns>Id of the new paper created</returns>
        /// <remarks>No SharePoint document is created</remarks>
        public int CreateNewWorkingPaper(DocumentModel newDocumentDetails)
        {
            Validate(newDocumentDetails.Classification, newDocumentDetails.Releasability);

            if (newDocumentDetails.Classification.Name == Classification.PublicName)
            {
                newDocumentDetails.Releasability = GetNoneReleasability();
            }

            _documentModel = newDocumentDetails;

            var workingPaperType = GetRepository<PaperDocumentType>().GetWorkingPaperType();
            var paper = BuildDomainModel(workingPaperType);
            GetRepository<Paper>().Save(paper);

            return paper.Id;
        }

        /// <summary>
        /// Checks to make sure an uploaded file has an extension/content type recognised by the system.
        /// </summary>
        /// <param name="file">The uploaded file to verify.</param>
        public void CheckUploadedFile(HttpPostedFileBase file)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file), "File cannot be null.");
            }

            var fileExtension = GetFileExtension(file.FileName);
            var isValid = GetRepository<FileType>().Get(
                fileType =>
                    fileType.ContentType == file.ContentType
                    && fileType.Extension == fileExtension)
                .Any();

            if (isValid == false)
            {
                throw new InvalidFileTypeException("Uploaded file is in an invalid file format.");
            }
        }

        /// <summary>
        /// Creates a new working paper and document in SharePoint
        /// </summary>
        /// <param name="newDocumentDetails">Details of the new paper</param>
        /// <param name="sharePointContext">SharePoint context to use when generating document in SharePoint</param>
        /// <returns>Id of the new Paper</returns>
        public int GenerateNewWorkingPaper(DocumentModel newDocumentDetails, ClientContext sharePointContext)
        {
            Validate(newDocumentDetails.Classification, newDocumentDetails.Releasability);

            if (newDocumentDetails.Classification.Name == Classification.PublicName)
            {
                newDocumentDetails.Releasability = GetNoneReleasability();
            }

            var workingPaperType = GetRepository<PaperDocumentType>().GetWorkingPaperType();

            var targetContentType = DocumentRevisionContentTypeIds.WorkingPaper;
            if (newDocumentDetails.TemplateType == TemplateType.Spreadsheet)
            {
                targetContentType = DocumentRevisionContentTypeIds.WorkingPaperSpreadsheet;
            }

            return GenerateNewPaper(workingPaperType, newDocumentDetails, sharePointContext, targetContentType);
        }

        /// <summary>
        /// Create a new information paper
        /// </summary>
        /// <param name="newDocumentDetails">Details of the new information paper</param>
        /// <returns>Id of the new document</returns>
        /// <remarks>No document is produce in SharePoint</remarks>
        public int CreateNewInformationPaper(DocumentModel newDocumentDetails)
        {
            Validate(newDocumentDetails.Classification, newDocumentDetails.Releasability);

            if (newDocumentDetails.Classification.Name == Classification.PublicName)
            {
                newDocumentDetails.Releasability = GetNoneReleasability();
            }

            _documentModel = newDocumentDetails;

            var informationPaperType = GetRepository<PaperDocumentType>().GetInformationPaperType();
            var paper = BuildDomainModel(informationPaperType);
            GetRepository<Paper>().Save(paper);

            return paper.Id;
        }

        /// <summary>
        /// Create a new General Document.
        /// </summary>
        /// <param name="newDocumentDetails">Details of the new General Document.</param>
        /// <returns>Id of the new document.</returns>
        public int CreateNewGeneralDocument(NewGeneralDocumentModel newDocumentDetails)
        {
            Validate(newDocumentDetails.Classification, newDocumentDetails.Releasability);

            if (newDocumentDetails.Classification.Name == Classification.PublicName)
            {
                newDocumentDetails.Releasability = GetNoneReleasability();
            }

            var generalDocumentType = GetRepository<GeneralDocumentType>().GetGeneralDocumentType();
            var generalDocument = BuildGeneralDocumentModel(newDocumentDetails);

            GetRepository<GeneralDocument>().Save(generalDocument);

            return generalDocument.Id;
        }

        /// <summary>
        /// Gets the file extension from a file name.
        /// </summary>
        /// <param name="fileName">File name or path containing the extension to extract.</param>
        /// <returns>File extension with the dot removed.</returns>
        private string GetFileExtension(string fileName)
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
        /// Builds domain model for paper
        /// </summary>
        /// <param name="paperType">Type of paper to build</param>
        /// <returns>New paper</returns>
        private Paper BuildDomainModel(PaperDocumentType paperType)
        {
            if (_documentModel.Classification.Name == Classification.PublicName)
            {
                _documentModel.Releasability = GetNoneReleasability();
            }

            var paperNumberGenerator = CreatePaperNumberGenerator(
                _documentModel.Meeting,
                _documentModel.Author.GetDocumentOwner(_documentModel.Meeting.Group),
                paperType);

            var paper = new Paper(paperNumberGenerator.GetNumber(), _documentModel.Author.GetDocumentOwner(_documentModel.Meeting.Group), paperType, _documentModel.Meeting.Group)
            {
                Title = _documentModel.Title,
                SequenceNumber = paperNumberGenerator.GetSequenceNumber()
            };
            paper.NewRevision(
                _documentModel.Meeting,
                _documentModel.Classification,
                _documentModel.Releasability);
            return paper;
        }

        /// <summary>
        /// Builds a <see cref="GeneralDocument"/> from the details provided.
        /// </summary>
        /// <param name="newDocumentDetails">New document details model to construct the <see cref="GeneralDocument"/>.</param>
        /// <returns>General Document, created from the <see cref="NewGeneralDocumentModel"/></returns>
        private GeneralDocument BuildGeneralDocumentModel(NewGeneralDocumentModel newDocumentDetails)
        {
            Validate(newDocumentDetails.Classification, newDocumentDetails.Releasability);

            if (newDocumentDetails.Classification.Name == Classification.PublicName)
            {
                newDocumentDetails.Releasability = GetNoneReleasability();
            }

            var documentType = GetRepository<GeneralDocumentType>().GetGeneralDocumentType();
            var documentNumber = CreateGeneralDocumentNumber(newDocumentDetails);

            var generalDocument = new GeneralDocument(
                documentNumber,
                newDocumentDetails.Author.GetDocumentOwner(newDocumentDetails.Group),
                documentType,
                newDocumentDetails.DocumentDate,
                newDocumentDetails.Group,
                newDocumentDetails.DocumentNumberGenerationType)
            {
                Title = newDocumentDetails.Title,
            };

            ValidateGeneralDocumentNumber(generalDocument);

            generalDocument.NewRevision(newDocumentDetails.Classification, newDocumentDetails.Releasability);

            return generalDocument;
        }

        /// <summary>
        /// Ensures that the provided <see cref="Document.DocumentNumberBase"/> is unique, and does not exist
        /// within the database.
        /// </summary>
        /// <param name="document">The <see cref="Document"/> to check.</param>
        /// <typeparam name="T">The <see cref="Document"/> type.</typeparam>
        public void ValidateDocumentNumberBase<T>(T document)
            where T : Document
        {
            if (string.IsNullOrWhiteSpace(document.DocumentNumberBase))
            {
                throw new ModelInvalidException("DocumentNumber", $"Document Number cannot be empty.");
            }

            var containsDocumentNumberBase = _unitOfWork.GetRepository<T>()
                .Get()
                .Where(doc => doc.DocumentNumberBase == document.DocumentNumberBase)
                .Any();
            if (containsDocumentNumberBase)
            {
                throw new ModelInvalidException("DocumentNumber", $"A Document with a number of '{document.DocumentNumberBase}' already exists.");
            }
        }

        /// <summary>
        /// Ensures the provided <see cref="GeneralDocument"/> has a valid <see cref="Document.DocumentNumber"/>.
        /// </summary>
        /// <param name="generalDocument">General Document Number to validate.</param>
        private void ValidateGeneralDocumentNumber(GeneralDocument generalDocument)
        {
            if (generalDocument.DocumentNumberGenerationType == DocumentNumberGenerationType.Custom)
            {
                ValidateDocumentNumberBase(generalDocument);
            }
            else
            {
                if (string.IsNullOrWhiteSpace(generalDocument.DocumentNumberBase))
                {
                    throw new ModelInvalidException("DocumentNumber", "General Document Number cannot be empty.");
                }

                var containsDocumentNumberBase = _unitOfWork.GetRepository<GeneralDocument>()
                    .Get()
                    .Where(doc =>
                        doc.DocumentNumberGenerationType == DocumentNumberGenerationType.Generated &&
                        doc.DocumentNumberBase == generalDocument.DocumentNumberBase &&
                        doc.Title == generalDocument.Title)
                    .Any();
                if (containsDocumentNumberBase)
                {
                    throw new ModelInvalidException("DocumentNumber", $"A General Document with a number of '{generalDocument.DocumentNumber}' already exists.");
                }
            }
        }

        /// <summary>
        /// Creates document number generator for the specified paper type.
        /// </summary>
        /// <param name="meeting">Meeting document will be submitted to.</param>
        /// <param name="originator">Originator of the document.</param>
        /// <param name="paperType">Paper type.</param>
        /// <returns>Configured generator.</returns>
        private PaperNumberGenerator CreatePaperNumberGenerator(Meeting meeting, DocumentOwner originator, PaperDocumentType paperType)
        {
            Validate(meeting.Classification, meeting.Releasability);

            if (meeting.Classification.Name == Classification.PublicName)
            {
                meeting.Releasability = GetNoneReleasability();
            }

            var paperNumberGenerator = new PaperNumberGenerator(_unitOfWork);

            paperNumberGenerator.SetPaperType(paperType)
                .SetOriginator(originator)
                .SetMeeting(meeting);

            return paperNumberGenerator;
        }

        /// <summary>
        /// Creates a new document number for a General Document type.
        /// </summary>
        /// <param name="documentDetails">The document details used for constructing the new number.</param>
        /// <returns>Document number.</returns>
        private string CreateGeneralDocumentNumber(NewGeneralDocumentModel documentDetails)
        {
            Validate(documentDetails.Classification, documentDetails.Releasability);

            if (documentDetails.Classification.Name == Classification.PublicName)
            {
                documentDetails.Releasability = GetNoneReleasability();
            }

            var documentNumber = string.Empty;
            if (documentDetails.AutoGenerateDocumentNumber)
            {
                var generalDocumentNumberGenerator = new GeneralDocumentNumberGenerator();
                generalDocumentNumberGenerator
                    .SetDate(documentDetails.DocumentDate)
                    .SetDocumentOwner(documentDetails.Author.GetDocumentOwner(documentDetails.Group))
                    .SetGroup(documentDetails.Group);

                documentNumber = generalDocumentNumberGenerator.GetNumber();
            }
            else
            {
                documentNumber = $"DOC-{documentDetails.CustomDocumentNumber}";
            }

            return documentNumber;
        }

        /// <summary>
        /// Generates a new <see cref="GeneralDocument"/> using the details supplied. Will also generate a docment in SharePoint.
        /// </summary>
        /// <param name="newDocumentDetails">The details of the new document.</param>
        /// <param name="sharePointContext">The SharePoint context to use when generating a document.</param>
        /// <param name="contentTypeId">SharePoint Content type</param>
        /// <returns>Database ID of the generated paper.</returns>
        private int GenerateNewGeneralDocument(
            NewGeneralDocumentModel newDocumentDetails,
            ClientContext sharePointContext,
            string contentTypeId)
        {
            Validate(newDocumentDetails.Classification, newDocumentDetails.Releasability);

            if (newDocumentDetails.Classification.Name == Classification.PublicName)
            {
                newDocumentDetails.Releasability = GetNoneReleasability();
            }

            _documentModel = newDocumentDetails;

            var generalDocument = BuildGeneralDocumentModel(newDocumentDetails);
            var revision = generalDocument.GetUnpublishedRevision();

            var templateCreatorFactory = new TemplateCreatorFactory(
                sharePointContext,
                contentTypeId,
                newDocumentDetails,
                revision,
                _imsHeaderLogoService,
                _groupLogoService);

            var generalDocumentCreator = templateCreatorFactory.GetTemplateCreatorForDocumentType();

            GetRepository<GeneralDocument>().Save(generalDocument);

            // Create the file in SharePoint.
            _documentRevisionService.DraftCheckIn(
                revision,
                generalDocumentCreator.GenerateStream(),
                GetFileTypeForTemplateType(newDocumentDetails.TemplateType),
                newDocumentDetails.Author,
                "Revision created from template.");
            GetRepository<Revision>().Save(revision);

            // Automatically check out to the author.
            _documentRevisionService.DraftCheckOut(revision, newDocumentDetails.Author);

            return generalDocument.Id;
        }

        /// <summary>
        /// Generates a new Paper document of the specified type using the details supplied. Will also generate a document in SharePoint
        /// </summary>
        /// <param name="type">Type of paper to generate</param>
        /// <param name="newDocumentDetails">Details of new document</param>
        /// <param name="sharePointContext">SharePoint context to use when generating a document</param>
        /// <param name="contentTypeId">SharePoint Content type</param>
        /// <returns>Database ID of the generated paper.</returns>
        private int GenerateNewPaper(
            PaperDocumentType type,
            DocumentModel newDocumentDetails,
            ClientContext sharePointContext,
            string contentTypeId)
        {
            Validate(newDocumentDetails.Classification, newDocumentDetails.Releasability);

            _documentModel = newDocumentDetails;

            if (_documentModel.Classification.Name == Classification.PublicName)
            {
                _documentModel.Releasability = GetNoneReleasability();
            }

            var paper = BuildDomainModel(type);
            var revision = paper.GetUnpublishedRevision();

            var templateCreatorFactory = new TemplateCreatorFactory(
                sharePointContext,
                contentTypeId,
                newDocumentDetails,
                revision,
                _imsHeaderLogoService,
                _groupLogoService);
            var paperCreator = templateCreatorFactory.GetTemplateCreatorForDocumentType();

            GetRepository<Paper>().Save(paper);

            // Create the file in SharePoint.
            _documentRevisionService.DraftCheckIn(
                revision,
                paperCreator.GenerateStream(),
                GetFileTypeForTemplateType(newDocumentDetails.TemplateType),
                newDocumentDetails.Author,
                "Revision created from template.");
            GetRepository<Revision>().Save(revision);

            // Automatically check out to the author.
            _documentRevisionService.DraftCheckOut(revision, newDocumentDetails.Author);

            return paper.Id;
        }

        /// <summary>
        /// Gets the FileType for the type of template.
        /// </summary>
        /// <param name="templateType">Template to get file type of.</param>
        /// <returns>File type for provided template.</returns>
        private FileType GetFileTypeForTemplateType(TemplateType? templateType)
        {
            var fileType = default(FileType);

            switch (templateType)
            {
                case TemplateType.Document:
                case null:
                    fileType = GetRepository<FileType>().GetDocx();
                    break;
                case TemplateType.Spreadsheet:
                    fileType = GetRepository<FileType>().GetXlsx();
                    break;
                case TemplateType.Presentation:
                    fileType = GetRepository<FileType>().GetPptx();
                    break;
                default:
                    throw new NotImplementedException("Template type not implemented.");
            }

            return fileType;
        }

        /// <summary>
        /// Generates a new change proposal with the basic template
        /// </summary>
        /// <param name="changeProposalDetails">Change Proposal Details</param>
        /// <param name="sharePointContext">SharePoint Context to manipulate SharePoint with</param>
        /// <returns>New Change Proposal</returns>
        public ChangeProposal GenerateNewChangeProposal(
            ChangeProposalModel changeProposalDetails,
            ClientContext sharePointContext)
        {
            Validate(changeProposalDetails.Classification, changeProposalDetails.Releasability);

            if (changeProposalDetails.Classification.Name == Classification.PublicName)
            {
                changeProposalDetails.Releasability = GetNoneReleasability();
            }

            var changeProposal = GenerateChangeProposal(changeProposalDetails);

            var revision = changeProposal.GetUnpublishedRevision();
            var changeProposalCreator = new WordprocessingCreator(
                sharePointContext,
                DocumentRevisionContentTypeIds.ChangeProposal,
                revision,
                _imsHeaderLogoService);

            GetRepository<ChangeProposal>().Save(changeProposal);

            // Create the file in SharePoint.
            _documentRevisionService.DraftCheckIn(
                revision,
                changeProposalCreator.GenerateStream(),
                GetRepository<FileType>().GetDocx(),
                changeProposalDetails.Author,
                "Revision created from template.");
            GetRepository<Revision>().Save(revision);

            // Automatically check out to the author.
            _documentRevisionService.DraftCheckOut(revision, changeProposalDetails.Author);

            return changeProposal;
        }

        /// <summary>
        /// Generate change proposal without the using a word template.
        /// </summary>
        /// <param name="changeProposalDetails">Details to generate the proposal using.</param>
        /// <returns>Generated change proposal.</returns>
        public ChangeProposal GenerateChangeProposal(ChangeProposalModel changeProposalDetails)
        {
            Validate(changeProposalDetails.Classification, changeProposalDetails.Releasability);

            if (changeProposalDetails.Classification.Name == Classification.PublicName)
            {
                changeProposalDetails.Releasability = GetNoneReleasability();
            }

            var documentNumberGenerator = new ChangeProposalNumberGenerator(_unitOfWork);

            var changeProposalType = GetRepository<CapabilityTeamDocumentType>().GetChangeProposalType();
            var changeProposalLongNumber = documentNumberGenerator.SetChangeProposalType(changeProposalDetails.ChangeProposalType)
                .SetConfigurationItem(changeProposalDetails.ConfigurationItem)
                .SetMultiDocumentGroup(changeProposalDetails.MultiDocumentGroup)
                .SetMeeting(changeProposalDetails.Meeting)
                .SetOriginator(changeProposalDetails.Author.GetDocumentOwner(changeProposalDetails.Meeting.Group))
                .GetNumber();

            var changeProposalNumber = documentNumberGenerator.GetNextChangeProposalNumber();

            var changeProposal = new ChangeProposal(
                changeProposalLongNumber,
                changeProposalDetails.Author.GetDocumentOwner(changeProposalDetails.Meeting.Group),
                changeProposalDetails.ConfigurationItem,
                changeProposalNumber,
                changeProposalType,
                changeProposalDetails.Meeting.Group);

            changeProposal.NewRevision(
                changeProposalDetails.Meeting,
                changeProposalDetails.Classification,
                changeProposalDetails.Releasability);

            changeProposal.CoordinatedImplementationRequired = changeProposalDetails.CoordinatedImplementation;
            changeProposal.NatoEffectiveDate = changeProposalDetails.Ned;
            changeProposal.TargetEdition = changeProposalDetails.TargetEdition;
            changeProposal.Title = changeProposalDetails.Title;
            changeProposal.NationalCode = changeProposalDetails.NationalCode;

            if (changeProposalDetails.ChangeProposalType == ChangeProposalType.MultiLink)
            {
                if (changeProposalDetails.MultiDocumentGroup != null)
                {
                    changeProposal.ChangeProposalGroup = changeProposalDetails.MultiDocumentGroup;
                }
                else
                {
                    var nextDocumentGroupNumber =
                        documentNumberGenerator.GetNextMultiLinkNumber();
                    var newDocumentGroup = new MultiDocumentGroup(
                        changeProposalDetails.Meeting.Group,
                        nextDocumentGroupNumber);
                    changeProposal.ChangeProposalGroup = newDocumentGroup;
                }
            }

            GetRepository<ChangeProposal>().Save(changeProposal);

            return changeProposal;
        }

        /// <summary>
        /// Get a repository of the specified type
        /// </summary>
        /// <typeparam name="TEntity">Type of entity</typeparam>
        /// <returns>Requested repository.</returns>
        private GenericRepository<TEntity> GetRepository<TEntity>()
            where TEntity : DataStoreEntityBase
        {
            return _unitOfWork.GetRepository<TEntity>();
        }

        /// <summary>
        /// Raises a new comment sheet revision. Creates a comment sheet if one does not already exist.
        /// </summary>
        /// <param name="changeProposal">The change proposal the comment sheet is for.</param>
        /// <param name="raisingUser">The user raising the comment sheet.</param>
        /// <param name="classification">The classification for the comment sheet.</param>
        /// <param name="releasability">The releasability of the comment sheet.</param>
        /// <param name="sharePointContext">Context to use when working with SharePoint.</param>
        /// <param name="createTemplate">Whether to create a template in SharePoint.</param>
        /// <returns>ID of the comment sheet the comment sheet revision belongs to.</returns>
        public int RaiseCommentSheet(
            ChangeProposal changeProposal,
            User raisingUser,
            Classification classification,
            Releasability releasability,
            ClientContext sharePointContext,
            bool createTemplate)
        {
            Validate(classification, releasability);

            if (classification.Name == Classification.PublicName)
            {
                releasability = GetNoneReleasability();
            }

            var commentSheetType = GetRepository<CapabilityTeamDocumentType>().GetCommentSheetType();

            return GenerateNewCommentSheet(
                commentSheetType,
                changeProposal,
                raisingUser,
                classification,
                releasability,
                sharePointContext,
                DocumentRevisionContentTypeIds.CommentSheet,
                createTemplate);
        }

        /// <summary>
        /// Generates a new comment sheet revision. Creates a comment sheet if one does not already exist.
        /// </summary>
        /// <param name="commentSheetType">Should always be the comment sheet type.</param>
        /// <param name="changeProposal">The change proposal the comment sheet is for.</param>
        /// <param name="raisingUser">The user raising the comment sheet.</param>
        /// <param name="classification">The classification for the comment sheet.</param>
        /// <param name="releasability">The releasability of the comment sheet.</param>
        /// <param name="sharePointContext">Context to use when working with SharePoint.</param>
        /// <param name="contentTypeId">The SharePoint content type for a comment sheet.</param>
        /// <param name="createTemplate">Whether to create a template in SharePoint.</param>
        /// <returns>ID of the comment sheet the comment sheet revision belongs to.</returns>
        private int GenerateNewCommentSheet(
            CapabilityTeamDocumentType commentSheetType,
            ChangeProposal changeProposal,
            User raisingUser,
            Classification classification,
            Releasability releasability,
            ClientContext sharePointContext,
            string contentTypeId,
            bool createTemplate)
        {
            Validate(classification, releasability);

            if (classification.Name == Classification.PublicName)
            {
                releasability = GetNoneReleasability();
            }

            var commentSheetRevision = changeProposal.RaiseCommentSheet(
                raisingUser.GetDocumentOwner(changeProposal.Group),
                changeProposal.Group.CurrentMeeting,
                classification,
                releasability,
                commentSheetType);

            GetRepository<ChangeProposal>().Save(changeProposal);
            var commentSheet = commentSheetRevision.Document;

            if (createTemplate)
            {
                var documentCreator = new WordprocessingCreator(sharePointContext, contentTypeId, commentSheetRevision, _imsHeaderLogoService);

                GetRepository<ChangeProposal>().Save(changeProposal);

                // Create the file in SharePoint.
                _documentRevisionService.DraftCheckIn(
                    commentSheetRevision,
                    documentCreator.GenerateStream(),
                    GetRepository<FileType>().GetDocx(),
                    raisingUser,
                    "Revision created from template.");
                GetRepository<Revision>().Save(commentSheetRevision);

                // Automatically check out to the author.
                _documentRevisionService.DraftCheckOut(commentSheetRevision, raisingUser);
            }

            return commentSheet.Id;
        }

        /// <summary>
        /// Raises a new comment sheet revision for a Multi Document.
        /// Creates a comment sheet if one does not already exist.
        /// </summary>
        /// <param name="multiGroupBase">The Multi Document group the comment sheet is for.</param>
        /// <param name="raisingUser">The user raising the comment sheet.</param>
        /// <param name="classification">The classification for the comment sheet.</param>
        /// <param name="releasability">The releasability of the comment sheet.</param>
        /// <param name="sharePointContext">Context to use when working with SharePoint.</param>
        /// <param name="createTemplate">Whether to create a template in SharePoint.</param>
        /// <returns>ID of the comment sheet the comment sheet revision belongs to.</returns>
        public int RaiseMultiLinkCommentSheet(
            ChangeProposalGroupBase multiGroupBase,
            User raisingUser,
            Classification classification,
            Releasability releasability,
            ClientContext sharePointContext,
            bool createTemplate)
        {
            Validate(classification, releasability);

            if (classification.Name == Classification.PublicName)
            {
                releasability = GetNoneReleasability();
            }

            var commentSheetType = GetRepository<CapabilityTeamDocumentType>().GetCommentSheetType();

            return GenerateNewMultiLinkCommentSheet(
                commentSheetType,
                multiGroupBase,
                raisingUser,
                classification,
                releasability,
                sharePointContext,
                DocumentRevisionContentTypeIds.CommentSheet,
                createTemplate);
        }

        /// <summary>
        /// Raises a new comment sheet revision for a Multi Document.
        /// Creates a comment sheet if one does not already exist.
        /// </summary>
        /// <param name="commentSheetType">Should always be the comment sheet type.</param>
        /// <param name="multiGroupBase">The Multi Document group the comment sheet is for.</param>
        /// <param name="raisingUser">The user raising the comment sheet.</param>
        /// <param name="classification">The classification for the comment sheet.</param>
        /// <param name="releasability">The releasability of the comment sheet.</param>
        /// <param name="sharePointContext">Context to use when working with SharePoint.</param>
        /// <param name="contentTypeId">The SharePoint content type for a comment sheet.</param>
        /// <param name="createTemplate">Whether to create a template in SharePoint.</param>
        /// <returns>ID of the comment sheet the comment sheet revision belongs to.</returns>
        private int GenerateNewMultiLinkCommentSheet(
            CapabilityTeamDocumentType commentSheetType,
            ChangeProposalGroupBase multiGroupBase,
            User raisingUser,
            Classification classification,
            Releasability releasability,
            ClientContext sharePointContext,
            string contentTypeId,
            bool createTemplate)
        {
            Validate(classification, releasability);

            if (classification.Name == Classification.PublicName)
            {
                releasability = GetNoneReleasability();
            }

            var commentSheetRevision = multiGroupBase.RaiseCommentSheet(
                raisingUser.GetDocumentOwner(multiGroupBase.Group),
                multiGroupBase.Group.CurrentMeeting,
                classification,
                releasability,
                commentSheetType);

            GetRepository<ChangeProposalGroupBase>().Save(multiGroupBase);
            var commentSheet = commentSheetRevision.Document;

            if (createTemplate)
            {
                var documentCreator = new WordprocessingCreator(sharePointContext, contentTypeId, commentSheetRevision, _imsHeaderLogoService);

                GetRepository<ChangeProposalGroupBase>().Save(multiGroupBase);

                // Create the file in SharePoint.
                _documentRevisionService.DraftCheckIn(
                    commentSheetRevision,
                    documentCreator.GenerateStream(),
                    GetRepository<FileType>().GetDocx(),
                    raisingUser,
                    "Revision created from template.");
                GetRepository<Revision>().Save(commentSheetRevision);

                // Automatically check out to the author.
                _documentRevisionService.DraftCheckOut(commentSheetRevision, raisingUser);
            }

            return commentSheet.Id;
        }

        /// <summary>
        /// Generates a new AC322 document from the details provided
        /// </summary>
        /// <param name="details">Details of the new document</param>
        /// <param name="sharePointContext">Context to use when working with SharePoint.</param>
        /// <returns>Generated document.</returns>
        public Ac322Document GenerateNewAc322Document(NewAc322Details details, ClientContext sharePointContext)
        {
            Validate(details.Classification, details.Releasability);

            if (details.Classification.Name == Classification.PublicName)
            {
                details.Releasability = GetNoneReleasability();
            }

            var ac322Document = GenerateNewAc322Document(details);

            var revision = ac322Document.GetUnpublishedRevision();

            var paperCreator = default(TemplateCreatorBase);
            if (details.TemplateType == null || details.TemplateType == TemplateType.Document)
            {
                paperCreator = new WordprocessingCreator(
                    sharePointContext,
                    DgwmRevisionContentTypeIds.Ac322Document,
                    revision,
                    _imsHeaderLogoService);
            }
            else if (details.TemplateType == TemplateType.Spreadsheet)
            {
                paperCreator = new SpreadsheetCreator(
                    sharePointContext,
                    DgwmRevisionContentTypeIds.Ac322DocumentSpreadsheet,
                    revision);
            }
            else
            {
                throw new NotImplementedException("Template type is not implemented.");
            }

            GetRepository<Ac322Document>().Save(ac322Document);

            // Create the file in SharePoint.
            _documentRevisionService.DraftCheckIn(
                revision,
                paperCreator.GenerateStream(),
                GetFileTypeForTemplateType(details.TemplateType),
                details.DocumentCreator,
                "Revision created from template.");
            GetRepository<Revision>().Save(revision);

            // Automatically check out to the author.
            _documentRevisionService.DraftCheckOut(revision, details.DocumentCreator);

            return ac322Document;
        }

        /// <summary>
        /// Creates a new AC322 document using the details provided
        /// </summary>
        /// <param name="details">Details of the new document</param>
        /// <returns>New AC322 document</returns>
        public Ac322Document GenerateNewAc322Document(NewAc322Details details)
        {
            Validate(details.Classification, details.Releasability);

            if (details.Classification.Name == Classification.PublicName)
            {
                details.Releasability = GetNoneReleasability();
            }

            var documentNumberGenerator = new Ac322DocumentNumberGenerator(_unitOfWork)
            {
                Caveat = details.Community,
                DocumentType = details.SubType,
                TargetSubStructure = details.TargetSubstructure,
                Year = details.Year
            };

            var ac322DocumentType = GetRepository<ImsDocumentType>().GetAc322DocumentType();

            var documentNumber = documentNumberGenerator.GetNumber();
            var sequenceNumber = documentNumberGenerator.GetNextSequenceNumber();

            var ac322Document = new Ac322Document(
                details.Year,
                sequenceNumber,
                details.SubType,
                details.Community,
                details.TargetSubstructure,
                details.DocumentCreator,
                documentNumber,
                details.DocumentCreator.GetUserOwner(),
                ac322DocumentType)
            {
                Title = details.Title,
                ActionOfficers = details.ActionOfficers,
                EndOfCommentOrSilence = details.EndOfCommentOrSilence,
                FrenchTranslationRequired = details.FrenchTranslationRequired,
                Remarks = details.Remarks,
                Addressee = details.Addressee,
                ActionType = details.ActionType,
                ActionSheetRequired = details.ActionSheetRequired,
                HeaderLogo = details.ImsHeaderLogo,
                Invited = details.Invited
            };
            ac322Document.SetCapabilityTeam(details.CapabilityTeam);
            ac322Document.SetSubordinateGroup(details.SubordinateGroup);

            ac322Document.NewRevision(details.Classification, details.Releasability);
            var repository = GetRepository<Ac322Document>();
            repository.Save(ac322Document);

            return ac322Document;
        }

        /// <summary>
        /// Generates a new IMSTAM document in the database.
        /// </summary>
        /// <param name="details">Details of the IMS document to be generated.</param>
        /// <returns>New IMSTAM document.</returns>
        public ImstamDocument GenerateNewImstamDocument(NewImsDetails details)
        {
            Validate(details.Classification, details.Releasability);

            var documentNumberGenerator = new ImstamDocumentNumberGenerator(_unitOfWork)
            {
                Year = details.Year
            };

            if (details.Classification.Name == Classification.PublicName)
            {
                details.Releasability = GetNoneReleasability();
            }

            var imstamDocumentType = GetRepository<ImsDocumentType>().GetImstamDocumentType();

            var documentNumber = documentNumberGenerator.GetNumber();
            var sequenceNumber = documentNumberGenerator.GetNextSequenceNumber();
            var nhqc3sGroup = GetNhqc3sGroup();

            var imstamDocument = new ImstamDocument(
                sequenceNumber,
                details.Year,
                nhqc3sGroup,
                details.DocumentCreator,
                documentNumber,
                details.DocumentCreator.GetUserOwner(),
                imstamDocumentType)
            {
                Title = details.Title,
                ActionOfficers = details.ActionOfficers,
                EndOfCommentOrSilence = details.EndOfCommentOrSilence,
                FrenchTranslationRequired = details.FrenchTranslationRequired,
                Remarks = details.Remarks,
                Addressee = details.Addressee,
                ActionType = details.ActionType,
                ActionSheetRequired = details.ActionSheetRequired
            };

            imstamDocument.NewRevision(details.Classification, details.Releasability);
            var repository = GetRepository<ImstamDocument>();
            repository.Save(imstamDocument);

            return imstamDocument;
        }

        /// <summary>
        /// Retrieves the NHQC3S group.
        /// </summary>
        /// <returns>The NHQC3S group.</returns>
        private Group GetNhqc3sGroup()
        {
            var groupRepository = GetRepository<Group>();
            var nhqc3sGroup = groupRepository.GetNhqc3s();
            return nhqc3sGroup;
        }

        /// <summary>
        /// Generates a new IMSTAM document in the database and SharePoint
        /// </summary>
        /// <param name="details">Details to generate the document using.</param>
        /// <param name="sharePointContext">Context to use when communicating with SharePoint.</param>
        /// <returns>Generated document.</returns>
        public ImstamDocument GenerateNewImstamDocument(NewImsDetails details, ClientContext sharePointContext)
        {
            Validate(details.Classification, details.Releasability);

            if (details.Classification.Name == Classification.PublicName)
            {
                details.Releasability = GetNoneReleasability();
            }

            var imstamDocument = GenerateNewImstamDocument(details);

            var revision = imstamDocument.GetUnpublishedRevision();

            var paperCreator = new WordprocessingCreator(
                sharePointContext,
                DgwmRevisionContentTypeIds.ImstamDocument,
                revision,
                _imsHeaderLogoService);

            GetRepository<ImstamDocument>().Save(imstamDocument);

            // Create the file in SharePoint.
            _documentRevisionService.DraftCheckIn(
                revision,
                paperCreator.GenerateStream(),
                GetRepository<FileType>().GetDocx(),
                details.DocumentCreator,
                "Revision created from template.");
            GetRepository<Revision>().Save(revision);

            // Automatically check out to the author.
            _documentRevisionService.DraftCheckOut(revision, details.DocumentCreator);

            return imstamDocument;
        }

        /// <summary>
        /// Generate a new AC322 Extension document, from either a template or a duplicate file.
        /// </summary>
        /// <param name="details">Details of the new document</param>
        /// <param name="sharePointContext">The sharepoint context to access the sharepoint system</param>
        /// <param name="currentUser">The user generating the document.</param>
        /// <returns>New AC322 Extension document, from either a template or a duplicate file</returns>
        public Ac322Document GenerateNewAc322Extension(
            NewAc322ExtensionDetails details,
            ClientContext sharePointContext,
            User currentUser)
        {
            Validate(details.Classification, details.Releasability);

            if (details.Classification.Name == Classification.PublicName)
            {
                details.Releasability = GetNoneReleasability();
            }

            var document = default(Ac322Document);
            if (details.SubType == Ac322DocumentSubType.Revision)
            {
                document = GenerateDuplicateAc322Extension(details, sharePointContext, currentUser);
            }
            else
            {
                document = GenerateNewAc322ExtensionFromTemplate(details, sharePointContext);
            }

            return document;
        }

        private Ac322Document GenerateDuplicateAc322Extension(
            NewAc322ExtensionDetails details,
            ClientContext sharePointContext,
            User currentUser)
        {
            Validate(details.Classification, details.Releasability);

            if (details.Classification.Name == Classification.PublicName)
            {
                details.Releasability = GetNoneReleasability();
            }

            var returnDocument = default(Ac322Document);
            var repo = GetRepository<Ac322Document>();
            var baseDocument = repo.Get(details.BaseDocumentId);

            var ac322Document = ConstructAc322Extension(details, baseDocument);

            var stream = _documentRevisionService.DraftFileStream(baseDocument.GetLatestPublishedRevision(), currentUser);

            using (var transaction = repo.BeginTransaction())
            {
                try
                {
                    ac322Document.NewRevision(details.Classification, details.Releasability);
                    repo.Save(ac322Document);

                    var revision = ac322Document.GetUnpublishedRevision();

                    repo.Save(ac322Document);

                    // Create the file in SharePoint.
                    _documentRevisionService.DraftCheckIn(
                        revision,
                        stream,
                        GetRepository<FileType>().GetDocx(),
                        details.DocumentCreator,
                        "Revision created from template.");
                    GetRepository<Revision>().Save(revision);

                    // Automatically check out to the author.
                    _documentRevisionService.DraftCheckOut(revision, details.DocumentCreator);

                    transaction.Commit();
                    returnDocument = ac322Document;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }

            return returnDocument;
        }

        /// <summary>
        /// Generates a new AC322 Extension from the details provided
        /// </summary>
        /// <param name="details">Details of the new document</param>
        /// <param name="sharePointContext">The sharepoint context to access the sharepoint system</param>
        /// <returns>New Ac322 Extension document from the details provided</returns>
        private Ac322Document GenerateNewAc322ExtensionFromTemplate(
            NewAc322ExtensionDetails details,
            ClientContext sharePointContext)
        {
            Validate(details.Classification, details.Releasability);

            if (details.Classification.Name == Classification.PublicName)
            {
                details.Releasability = GetNoneReleasability();
            }

            var returnDocument = default(Ac322Document);
            var repo = GetRepository<Ac322Document>();
            var baseDocument = repo.Get(details.BaseDocumentId);
            var ac322Document = ConstructAc322Extension(details, baseDocument);

            var transaction = repo.BeginTransaction();
            try
            {
                ac322Document.NewRevision(details.Classification, details.Releasability);
                repo.Save(ac322Document);
                var revision = ac322Document.GetUnpublishedRevision();

                var paperCreator = default(WordprocessingCreator);
                if (ac322Document.SubType == Ac322DocumentSubType.ActionSheet)
                {
                    paperCreator = new WordprocessingCreator(
                        sharePointContext,
                        DgwmRevisionContentTypeIds.ActionSheet,
                        revision,
                        _imsHeaderLogoService);
                }
                else
                {
                    paperCreator = new WordprocessingCreator(
                        sharePointContext,
                        DgwmRevisionContentTypeIds.Ac322Document,
                        revision,
                        _imsHeaderLogoService);
                }

                repo.Save(ac322Document);

                // Create the file in SharePoint.
                _documentRevisionService.DraftCheckIn(
                    revision,
                    paperCreator.GenerateStream(),
                    GetRepository<FileType>().GetDocx(),
                    details.DocumentCreator,
                    "Revision created from template.");
                GetRepository<Revision>().Save(revision);

                // Automatically check out to the author.
                _documentRevisionService.DraftCheckOut(revision, details.DocumentCreator);

                transaction.Commit();
                returnDocument = ac322Document;
            }
            catch (Exception)
            {
                transaction.Rollback();
                throw;
            }

            return returnDocument;
        }

        /// <summary>
        /// Retrieve the correct content type id for an Ac322 Document and its subytpes.
        /// </summary>
        /// <param name="document">Document to determine content type for</param>
        /// <returns>Sharepoint Content Id for an AC322 Document</returns>
        private string GetContentTypeIDForAc322(Ac322Document document)
        {
            var id = string.Empty;
            if (document == null)
            {
                throw new ArgumentNullException("document", "Ac322 Document cannot be null.");
            }

            switch (document.SubType)
            {
                case Ac322DocumentSubType.ActionSheet:
                    id = DgwmRevisionContentTypeIds.ActionSheet;
                    break;
                default:
                    id = DgwmRevisionContentTypeIds.Ac322Document;
                    break;
            }

            return id;
        }

        /// <summary>
        /// Create a new AC322 Extension revision
        /// </summary>
        /// <param name="details">Details of the extension document</param>
        /// <returns>New AC322 Extension revision</returns>
        public Ac322Document GenerateNewAc322Extension(NewAc322ExtensionDetails details)
        {
            Validate(details.Classification, details.Releasability);

            if (details.Classification.Name == Classification.PublicName)
            {
                details.Releasability = GetNoneReleasability();
            }

            var repo = GetRepository<Ac322Document>();
            var baseDocument = repo.Get(details.BaseDocumentId);
            var ac322Document = ConstructAc322Extension(details, baseDocument);

            ac322Document.NewRevision(details.Classification, details.Releasability);
            repo.Save(ac322Document);

            return ac322Document;
        }

        /// <summary>
        /// Generates a new IMS document.
        /// </summary>
        /// <param name="details">Details to use when generating the IMS document.</param>
        /// <returns>Generated IMS document.</returns>
        public ImsDocument GenerateNewExternalImsDocument(NewExternalImsDocumentDetails details)
        {
            Validate(details.Classification, details.Releasability);

            if (details.Classification.Name == Classification.PublicName)
            {
                details.Releasability = GetNoneReleasability();
            }

            var imsDocument = CreateExternalDocumentFromDetails(details);

            imsDocument.Title = details.Title;
            imsDocument.ActionOfficers = details.ActionOfficers;
            imsDocument.EndOfCommentOrSilence = details.EndOfCommentOrSilence;
            imsDocument.FrenchTranslationRequired = details.FrenchTranslationRequired;
            imsDocument.Remarks = details.Remarks;
            imsDocument.Addressee = details.Addressee;
            imsDocument.ActionType = details.ActionType;
            imsDocument.ActionSheetRequired = details.ActionSheetRequired;

            imsDocument.NewRevision(details.Classification, details.Releasability);
            var repository = GetRepository<ImsDocument>();
            repository.Save(imsDocument);

            return imsDocument;
        }

        /// <summary>
        /// Generates a new MCM document in the database.
        /// </summary>
        /// <param name="details">Data to use when generating the new document.</param>
        /// <returns>Newly created MCM document.</returns>
        public McmDocument GenerateNewMcmDocument(NewMcmDocumentDetails details)
        {
            Validate(details.Classification, details.Releasability);

            if (details.Classification.Name == Classification.PublicName)
            {
                details.Releasability = GetNoneReleasability();
            }

            var mcmDocument = new McmDocument(
                GetNhqc3sGroup(), // Substructure for MCM documents is always NHQC3S.
                details.DocumentCreator,
                details.DocumentNumber,
                details.DocumentCreator.GetUserOwner(),
                GetRepository<ImsDocumentType>().GetMcmDocumentType())
            {
                Title = details.Title,
                ActionOfficers = details.ActionOfficers,
                FrenchTranslationRequired = details.FrenchTranslationRequired,
                Remarks = details.Remarks,
                TteNumber = details.TteNumber
            };

            // Generate the initial draft revision.
            mcmDocument.NewRevision(details.Classification, details.Releasability);

            GetRepository<McmDocument>().Save(mcmDocument);
            return mcmDocument;
        }

        /// <summary>
        /// Generate a new MCM document in the database and within SharePoint.
        /// </summary>
        /// <param name="details">Data to use when generating the new document.</param>
        /// <param name="sharePointContext">Context to use to communicate with SharePoint.</param>
        /// <returns>Newly created MCM document.</returns>
        public McmDocument GenerateNewMcmDocument(NewMcmDocumentDetails details, ClientContext sharePointContext)
        {
            Validate(details.Classification, details.Releasability);

            if (details.Classification.Name == Classification.PublicName)
            {
                details.Releasability = GetNoneReleasability();
            }

            var mcmDocument = GenerateNewMcmDocument(details);

            var revision = mcmDocument.GetUnpublishedRevision();

            var contentTypeId = GetImsContentTypeId(mcmDocument.Type);
            var paperCreator = new WordprocessingCreator(sharePointContext, contentTypeId, revision, _imsHeaderLogoService);

            GetRepository<McmDocument>().Save(mcmDocument);

            // Create the file in SharePoint.
            _documentRevisionService.DraftCheckIn(
                revision,
                paperCreator.GenerateStream(),
                GetRepository<FileType>().GetDocx(),
                details.DocumentCreator,
                "Revision created from template.");
            GetRepository<Revision>().Save(revision);

            // Automatically check out to the author.
            _documentRevisionService.DraftCheckOut(revision, details.DocumentCreator);

            return mcmDocument;
        }

        /// <summary>
        /// Creates the correct IMS document from the details provided
        /// </summary>
        /// <param name="details">Details of the document</param>
        /// <returns>New IMS document</returns>
        private ImsDocument CreateExternalDocumentFromDetails(NewExternalImsDocumentDetails details)
        {
            Validate(details.Classification, details.Releasability);

            if (details.Classification.Name == Classification.PublicName)
            {
                details.Releasability = GetNoneReleasability();
            }

            var imsDocument = default(ImsDocument);
            var nhqc3sGroup = GetNhqc3sGroup();

            var documentTypeRepository = GetRepository<ImsDocumentType>();

            switch (details.NewDocumentType)
            {
                case NewExternalImsDocumentType.IMSM:
                    imsDocument = new ImsmDocument(
                        nhqc3sGroup,
                        details.DocumentCreator,
                        details.DocumentNumber,
                        details.DocumentCreator.GetUserOwner(),
                        documentTypeRepository.GetImsmDocumentType());
                    break;
                case NewExternalImsDocumentType.IMSWM:
                    imsDocument = new ImswmDocument(
                        nhqc3sGroup,
                        details.DocumentCreator,
                        details.DocumentNumber,
                        details.DocumentCreator.GetUserOwner(),
                        documentTypeRepository.GetImswmDocumentType());
                    break;
            }

            return imsDocument;
        }

        /// <summary>
        /// Generates a new MCM,IMSWM or IMSM document in the database and SharePoint.
        /// </summary>
        /// <param name="details">Details of the document.</param>
        /// <param name="sharePointContext">SharePoint context to use in store document to SharePoint.</param>
        /// <returns>New Ims document</returns>
        public ImsDocument GenerateNewExternalImsDocument(
            NewExternalImsDocumentDetails details,
            ClientContext sharePointContext)
        {
            Validate(details.Classification, details.Releasability);

            var imsDocument = GenerateNewExternalImsDocument(details);

            var revision = imsDocument.GetUnpublishedRevision();

            if (revision.Classification.Name == Classification.PublicName)
            {
                revision.Releasability = GetNoneReleasability();
            }

            var contentTypeId = GetImsContentTypeId(imsDocument.Type);
            var paperCreator = new WordprocessingCreator(sharePointContext, contentTypeId, revision, _imsHeaderLogoService);

            GetRepository<ImsDocument>().Save(imsDocument);

            // Create the file in SharePoint.
            _documentRevisionService.DraftCheckIn(
                revision,
                paperCreator.GenerateStream(),
                GetRepository<FileType>().GetDocx(),
                details.DocumentCreator,
                "Revision created from template.");
            GetRepository<Revision>().Save(revision);

            // Automatically check out to the author.
            _documentRevisionService.DraftCheckOut(revision, details.DocumentCreator);

            return imsDocument;
        }

        /// <summary>
        /// Gets the content type ID for an external IMS document.
        /// </summary>
        /// <param name="documentType">The type of the external IMS document.</param>
        /// <returns>The content type ID for the document.</returns>
        private string GetImsContentTypeId(DocumentType documentType)
        {
            var contentTypeId = default(string);

            if (documentType.Id == GetRepository<ImsDocumentType>().GetMcmDocumentType().Id)
            {
                contentTypeId = DgwmRevisionContentTypeIds.McmDocument;
            }
            else if (documentType.Id == GetRepository<ImsDocumentType>().GetImswmDocumentType().Id)
            {
                contentTypeId = DgwmRevisionContentTypeIds.ImswmDocument;
            }
            else if (documentType.Id == GetRepository<ImsDocumentType>().GetImsmDocumentType().Id)
            {
                contentTypeId = DgwmRevisionContentTypeIds.ImsmDocument;
            }
            else
            {
                throw new NotImplementedException("IMS Document type is not implemented.");
            }

            return contentTypeId;
        }

        /// <summary>
        /// Generates a new NHQC3S document in the database
        /// </summary>
        /// <param name="details">Details of the new document to be generated</param>
        /// <returns>New NHQC3S document</returns>
        public Nhqc3sDocument GenerateNewNhqc3sDocument(NewNhqc3sDetails details)
        {
            Validate(details.Classification, details.Releasability);

            if (details.Classification.Name == Classification.PublicName)
            {
                details.Releasability = GetNoneReleasability();
            }

            var documentNumberGenerator = new Nhqc3sDocumentNumberGenerator(_unitOfWork)
            {
                Year = details.Year,
                Branch = details.Branch
            };

            var nhqc3SDocumentType = GetRepository<ImsDocumentType>().GetNhqc3sDocumentType();

            var documentNumber = documentNumberGenerator.GetNumber();
            var sequenceNumber = documentNumberGenerator.GetNextSequenceNumber();
            var nhqc3sGroup = GetNhqc3sGroup();

            var nhqc3sDocument = new Nhqc3sDocument(
                details.Branch,
                sequenceNumber,
                details.Year,
                nhqc3sGroup,
                details.DocumentCreator,
                documentNumber,
                details.DocumentCreator.GetUserOwner(),
                nhqc3SDocumentType)
            {
                Title = details.Title,
                ActionOfficers = details.ActionOfficers,
                EndOfCommentOrSilence = details.EndOfCommentOrSilence,
                FrenchTranslationRequired = details.FrenchTranslationRequired,
                Remarks = details.Remarks,
                Addressee = details.Addressee,
                ActionType = details.ActionType,
                ActionSheetRequired = details.ActionSheetRequired
            };

            nhqc3sDocument.NewRevision(details.Classification, details.Releasability);
            var repository = GetRepository<Nhqc3sDocument>();
            repository.Save(nhqc3sDocument);

            return nhqc3sDocument;
        }

        /// <summary>
        /// Generates a new NHQC3S document in the database and SharePoint
        /// </summary>
        /// <param name="details">Details of the document to be generated</param>
        /// <param name="sharePointContext">Context with SharePoint to upload file to</param>
        /// <returns>Newly generated document</returns>
        public Nhqc3sDocument GenerateNewNhqc3sDocument(NewNhqc3sDetails details, ClientContext sharePointContext)
        {
            Validate(details.Classification, details.Releasability);

            var nhqc3sDocument = GenerateNewNhqc3sDocument(details);

            var revision = nhqc3sDocument.GetUnpublishedRevision();

            var paperCreator = default(TemplateCreatorBase);
            if (details.TemplateType == null || details.TemplateType == TemplateType.Document)
            {
                paperCreator = new WordprocessingCreator(
                    sharePointContext,
                    DgwmRevisionContentTypeIds.Nhqc3sDocument,
                    revision,
                    _imsHeaderLogoService);
            }
            else if (details.TemplateType == TemplateType.Spreadsheet)
            {
                paperCreator = new SpreadsheetCreator(
                    sharePointContext,
                    DgwmRevisionContentTypeIds.Nhqc3sDocumentSpreadsheet,
                    revision);
            }
            else
            {
                throw new NotImplementedException("Template type is not implemented.");
            }

            GetRepository<Nhqc3sDocument>().Save(nhqc3sDocument);

            // Create the file in SharePoint.
            _documentRevisionService.DraftCheckIn(
                revision,
                paperCreator.GenerateStream(),
                GetFileTypeForTemplateType(details.TemplateType),
                details.DocumentCreator,
                "Revision created from template.");
            GetRepository<Revision>().Save(revision);

            // Automatically check out to the author.
            _documentRevisionService.DraftCheckOut(revision, details.DocumentCreator);

            return nhqc3sDocument;
        }

        /// <summary>
        /// Creates a new AC/322 document model.
        /// </summary>
        /// <param name="details">Details to use when generating the document.</param>
        /// <param name="baseDocument">Document being extended.</param>
        /// <returns>Created AC/322 document.</returns>
        public Ac322Document ConstructAc322Extension(NewAc322ExtensionDetails details, Ac322Document baseDocument)
        {
            Validate(details.Classification, details.Releasability);

            if (details.Classification.Name == Classification.PublicName)
            {
                details.Releasability = GetNoneReleasability();
            }

            if (baseDocument.Classification.Name == Classification.PublicName)
            {
                baseDocument
                    .Revisions
                    .OrderByDescending(x => x.RevisionNumber)
                    .FirstOrDefault()
                    .Releasability = GetNoneReleasability();
            }

            var documentNumberGenerator = new Ac322ExtensionNumberGenerator(_unitOfWork)
            {
                BaseDocument = baseDocument,
                DocumentType = details.SubType,
            };

            var ac322DocumentType = GetRepository<ImsDocumentType>().GetAc322DocumentType();
            var documentNumber = documentNumberGenerator.GetNumber();

            var ac322Document = new Ac322Document(
                details.Year,
                0,
                details.SubType,
                details.Community,
                details.TargetSubstructure,
                details.DocumentCreator,
                documentNumber,
                details.DocumentCreator.GetUserOwner(),
                ac322DocumentType,
                default(int),
                baseDocument)
            {
                Title = details.Title,
                ActionOfficers = details.ActionOfficers,
                EndOfCommentOrSilence = details.EndOfCommentOrSilence,
                FrenchTranslationRequired = details.FrenchTranslationRequired,
                Remarks = details.Remarks,
                Addressee = details.Addressee,
                ActionType = details.ActionType,
                ActionSheetRequired = details.ActionSheetRequired,
                Invited = details.Invited
            };
            ac322Document.SetCapabilityTeam(details.CapabilityTeam);
            ac322Document.SetSubordinateGroup(details.SubordinateGroup);

            return ac322Document;
        }

        /// <summary>
        /// Generates a new presentation.
        /// </summary>
        /// <param name="newDocumentDetails">Details of the document to create</param>
        /// <param name="sharePointContext">The context to use when communicating with SharePoint.</param>
        /// <returns>Database ID of the generated presentation.</returns>
        public int GenerateNewPresentation(DocumentModel newDocumentDetails, ClientContext sharePointContext)
        {
            Validate(newDocumentDetails.Classification, newDocumentDetails.Releasability);

            if (newDocumentDetails.Classification.Name == Classification.PublicName)
            {
                newDocumentDetails.Releasability = GetNoneReleasability();
            }

            var presentationType = GetRepository<PaperDocumentType>().GetPresentationType();
            newDocumentDetails.TemplateType = TemplateType.Presentation;

            return GenerateNewPaper(
                presentationType,
                newDocumentDetails,
                sharePointContext,
                DocumentRevisionContentTypeIds.Presentation);
        }

        /// <summary>
        /// Creates a new presentation.
        /// </summary>
        /// <param name="newDocumentDetails">Details of the new presentation.</param>
        /// <returns>CMS database ID of the new document.</returns>
        /// <remarks>No document is produced in SharePoint.</remarks>
        public int CreateNewPresentation(DocumentModel newDocumentDetails)
        {
            Validate(newDocumentDetails.Classification, newDocumentDetails.Releasability);

            _documentModel = newDocumentDetails;

            if (_documentModel.Classification.Name == Classification.PublicName)
            {
                _documentModel.Releasability = GetNoneReleasability();
            }

            var presentationPaperType = GetRepository<PaperDocumentType>().GetPresentationType();
            var paper = BuildDomainModel(presentationPaperType);
            GetRepository<Paper>().Save(paper);

            return paper.Id;
        }

        /// <summary>
        /// Gets the 'None' <see cref="Releasability"/>.
        /// </summary>
        /// <returns>The 'None' <see cref="Releasability"/>.</returns>
        public Releasability GetNoneReleasability()
        {
            return _releasabilityService.GetNoneReleasability();
        }

        /// <summary>
        /// Method for validating the documents before they get saved to the database.
        /// </summary>
        /// <param name="classification">The classification to validate.</param>
        /// <param name="releasability">The releasability to validate.</param>
        private void Validate(Classification classification, Releasability releasability)
        {
            if (classification.Name != Classification.PublicName
                && releasability == null)
            {
                throw new ModelInvalidException("Releasability", "Cannot be null.");
            }
        }
    }
}
