using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Models;
using Nato.Cms.Domain.Services.DocumentService.Models.IMS;
using Nato.Cms.Domain.Services.DocumentService.TemplateCreators;
using Nato.Cms.Domain.Services.GroupLogoService;
using Nato.Cms.Domain.Services.ImsHeaderLogoService;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;
using File = Nato.Cms.Models.Domain.File;
using Group = Nato.Cms.Models.Domain.Group;
using User = Nato.Cms.Models.Domain.User;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Service for documents
    /// </summary>
    public class DocumentsService
    {
        /// <summary>
        /// Collaboration mail sender to be used to communicate with users about a collaboration
        /// </summary>
        private readonly CollaborationMailSender m_collaborationMailSender;

        /// <summary>
        /// Service to use when working with group logos.
        /// </summary>
        private readonly IGroupLogoService m_groupLogoService;

        /// <summary>
        /// Service to use when working with IMS header logos.
        /// </summary>
        private readonly IImsHeaderLogoService m_imsHeaderLogoService;

        /// <summary>
        /// Logger used by the service
        /// </summary>
        private readonly ILogger m_logger;

        /// <summary>
        /// Data store this service will use
        /// </summary>
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// Document model service is currently working on
        /// </summary>
        private DocumentModel m_documentModel;

        /// <summary>
        /// Service for documents
        /// </summary>
        /// <param name="unitOfWork">Data store this service will use</param>
        /// <param name="notificationService">Notification service this service will use</param>
        /// <param name="logger">Logger this service will use</param>
        /// <param name="imsHeaderLogoService">Service to use when working with IMS header logos.</param>
        /// <param name="groupLogoService">Service to use when working with group logos.</param>
        public DocumentsService(
            UnitOfWork unitOfWork,
            INotificationService notificationService,
            ILogger logger,
            IImsHeaderLogoService imsHeaderLogoService,
            IGroupLogoService groupLogoService)
        {
            m_collaborationMailSender = new CollaborationMailSender(notificationService);
            m_unitOfWork = unitOfWork;
            m_logger = logger;
            m_imsHeaderLogoService = imsHeaderLogoService;
            m_groupLogoService = groupLogoService;
        }

        /// <summary>
        /// Generates a new information paper
        /// </summary>
        /// <param name="document">Details of the document to create</param>
        public int GenerateNewInformationPaper(DocumentModel newDocumentDetails, ClientContext sharePointContext)
        {
            var informationPaperType = GetRepository<PaperDocumentType>().GetInformationPaperType();

            var targetContentType = WorkingPaperContentType.CONTENT_TYPE_ID;
            if (newDocumentDetails.TemplateType == TemplateType.Spreadsheet)
            {
                targetContentType = InformationPaperContentType.CONTENT_TYPE_ID;
            }

            return GenerateNewPaper(informationPaperType, newDocumentDetails, sharePointContext, targetContentType);
        }

        /// <summary>
        /// Builds domain model for paper
        /// </summary>
        /// <param name="paperType">Type of paper to build</param>
        /// <returns>New paper</returns>
        private Paper BuildDomainModel(PaperDocumentType paperType)
        {
            var documentNumber = CreatePaperNumber(
                m_documentModel.Meeting,
                m_documentModel.Author.GetParticipatingEntity(),
                paperType);

            var informationPaper = new Paper(documentNumber, m_documentModel.Author.GetParticipatingEntity(), paperType)
            {
                Title = m_documentModel.Title
            };
            informationPaper.NewRevision(
                m_documentModel.Meeting,
                m_documentModel.Classification,
                m_documentModel.Releasability);
            return informationPaper;
        }

        /// <summary>
        /// Creates new document number for the specified paper type
        /// </summary>
        /// <param name="meeting">Meeting document will be submitted to</param>
        /// <param name="originator">Originator of the document</param>
        /// <param name="paperType">Paper type</param>
        /// <returns>Document number</returns>
        private string CreatePaperNumber(Meeting meeting, DocumentOwner originator, PaperDocumentType paperType)
        {
            var paperNumberGenerator = new PaperNumberGenerator(m_unitOfWork);

            paperNumberGenerator.SetPaperType(paperType)
                .SetOriginator(originator)
                .SetMeeting(meeting);

            return paperNumberGenerator.GetNumber();
        }

        /// <summary>
        /// Creates a new working paper and document in SharePoint
        /// </summary>
        /// <param name="newDocumentDetails">Details of the new paper</param>
        /// <param name="sharePointContext">SharePoint context to use when generating document in SharePoint</param>
        /// <returns>Id of the new Paper</returns>
        public int GenerateNewWorkingPaper(DocumentModel newDocumentDetails, ClientContext sharePointContext)
        {
            var workingPaperType = GetRepository<PaperDocumentType>().GetWorkingPaperType();

            var targetContentType = WorkingPaperContentType.CONTENT_TYPE_ID;
            if (newDocumentDetails.TemplateType == TemplateType.Spreadsheet)
            {
                targetContentType = WorkingPaperSpreadsheetContentType.CONTENT_TYPE_ID;
            }

            return GenerateNewPaper(workingPaperType, newDocumentDetails, sharePointContext, targetContentType);
        }

        /// <summary>
        /// Creates a new working paper
        /// </summary>
        /// <param name="newDocumentDetails">Details of the document</param>
        /// <returns>Id of the new paper created</returns>
        /// <remarks>No SharePoint document is created</remarks>
        public int CreateNewWorkingPaper(DocumentModel newDocumentDetails)
        {
            m_documentModel = newDocumentDetails;

            var workingPaperType = GetRepository<PaperDocumentType>().GetWorkingPaperType();
            var paper = BuildDomainModel(workingPaperType);
            GetRepository<Paper>().Save(paper);

            return paper.Id;
        }

        /// <summary>
        /// Create a new information paper
        /// </summary>
        /// <param name="newDocumentDetails">Details of the new information paper</param>
        /// <returns>Id of the new document</returns>
        /// <remarks>No document is produce in SharePoint</remarks>
        public int CreateNewInformationPaper(DocumentModel newDocumentDetails)
        {
            m_documentModel = newDocumentDetails;

            var informationPaperType = GetRepository<PaperDocumentType>().GetInformationPaperType();
            var paper = BuildDomainModel(informationPaperType);
            GetRepository<Paper>().Save(paper);

            return paper.Id;
        }

        /// <summary>
        /// Generates a new Paper document of the specified type using the details supplied. Will also generate a document in SharePoint
        /// </summary>
        /// <param name="type">Type of paper to generate</param>
        /// <param name="newDocumentDetails">Details of new document</param>
        /// <param name="sharePointContext">SharePoint context to use when generating a document</param>
        /// <param name="contentTypeId">SharePoint Content type</param>
        /// <returns></returns>
        private int GenerateNewPaper(
            PaperDocumentType type,
            DocumentModel newDocumentDetails,
            ClientContext sharePointContext,
            string contentTypeId)
        {
            m_documentModel = newDocumentDetails;

            var paper = BuildDomainModel(type);
            var revision = paper.GetUnpublishedRevision();

            var fileType = GetFileTypeForTemplateType(newDocumentDetails.TemplateType);

            var escapedFilename =
                SharePointFilenameValidator.GetValidSharePointFilename(revision.DocumentNumberForRevision);
            var file = new File(escapedFilename, fileType, m_documentModel.Author);
            revision.AttachFile(file);

            var templateCreatorFactory = new TemplateCreatorFactory(
                sharePointContext,
                contentTypeId,
                newDocumentDetails,
                revision,
                m_imsHeaderLogoService,
                m_groupLogoService);
            var paperCreator = templateCreatorFactory.GetTemplateCreatorForDocumentType();

            GetRepository<Paper>().Save(paper);

            var sharePointDraftCreator = new SharePointDraftCreator(sharePointContext, m_logger);
            sharePointDraftCreator.SaveDraft(revision, paperCreator.GenerateStream(), fileType);

            return paper.Id;
        }

        /// <summary>
        /// Gets the FileType for the type of template.
        /// </summary>
        /// <param name="templateType"></param>
        /// <returns></returns>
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
            var changeProposal = GenerateChangeProposal(changeProposalDetails);

            var revision = changeProposal.GetUnpublishedRevision();
            var changeProposalCreator = new ChangeProposalCreator(sharePointContext, revision);
            var fileType = GetRepository<FileType>().GetDocx();
            var escapedFilename =
                SharePointFilenameValidator.GetValidSharePointFilename(revision.DocumentNumberForRevision);
            var file = new File(escapedFilename, fileType, changeProposalDetails.Author);
            revision.AttachFile(file);

            GetRepository<ChangeProposal>().Save(changeProposal);

            var sharePointDraftCreator = new SharePointDraftCreator(sharePointContext, m_logger);
            sharePointDraftCreator.SaveDraft(
                revision,
                changeProposalCreator.GenerateStream(),
                GetRepository<FileType>().GetDocx());

            return changeProposal;
        }

        /// <summary>
        /// Generate change proposal without the using a word template.
        /// </summary>
        /// <param name="changeProposalDetails"></param>
        /// <returns></returns>
        public ChangeProposal GenerateChangeProposal(ChangeProposalModel changeProposalDetails)
        {
            var documentNumberGenerator = new ChangeProposalNumberGenerator(m_unitOfWork);

            var changeProposalType = GetRepository<CapabilityTeamDocumentType>().GetChangeProposalType();
            var cpLongNumber = documentNumberGenerator.SetChangeProposalType(changeProposalDetails.ChangeProposalType)
                .SetConfigurationItem(changeProposalDetails.ConfigurationItem)
                .SetMultiDocumentGroup(changeProposalDetails.MultiDocumentGroup)
                .SetMeeting(changeProposalDetails.Meeting)
                .SetOriginator(changeProposalDetails.Author.GetParticipatingEntity())
                .GetNumber();

            var cpNumber = documentNumberGenerator.GetNextChangeProposalNumber();

            var changeProposal = new ChangeProposal(
                cpLongNumber,
                changeProposalDetails.Author.GetParticipatingEntity(),
                changeProposalDetails.ConfigurationItem,
                cpNumber,
                changeProposalType);

            changeProposal.NewRevision(
                changeProposalDetails.Meeting,
                changeProposalDetails.Classification,
                changeProposalDetails.Releasability);

            changeProposal.CoordinatedImplementationRequired = changeProposalDetails.CoordinatedImplementation;
            changeProposal.NatoEffectiveDate = changeProposalDetails.Ned;
            changeProposal.TargetEdition = changeProposalDetails.TargetEdition;
            changeProposal.Title = changeProposalDetails.Title;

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
        /// <returns></returns>
        private GenericRepository<TEntity> GetRepository<TEntity>()
            where TEntity : DataStoreEntityBase
        {
            return m_unitOfWork.GetRepository<TEntity>();
        }

        /// <summary>
        /// Starts a phase of a collaboration on a document revision
        /// </summary>
        /// <param name="endDate">End date for the collaboration</param>
        /// <param name="revision">Revision to be collaborated on</param>
        /// <param name="collaborators">People to collaborate on document</param>
        /// <param name="user">The user making the request</param>
        /// <param name="message">Optional message to send to the collaborators.</param>
        /// <returns>Created collaboration document</returns>
        public DocumentCollaboration StartCollaboration(
            DateTime endDate,
            Revision revision,
            IEnumerable<Collaborator> collaborators,
            SystemUser user,
            string message = "")
        {
            ValidateStartCollaborationParameters(endDate, revision, collaborators);
            var collaboration = CreateCollaboration(endDate, revision, collaborators);
            collaboration.SetUserWhoStartedCollaboration(user.CmsUser);
            InitiateCollaboration(collaboration, message);
            return collaboration;
        }

        /// <summary>
        /// Stop collaboration for all documents that have exceeded the <see cref="DocumentCollaboration"/> TargetEndDate
        /// </summary>
        public void EndElapsedCollaborations()
        {
            var itemUnderCollaboration = default(List<DocumentCollaboration>);

            itemUnderCollaboration = GetRepository<DocumentCollaboration>()
                .Get(dc => dc.TargetEndDate < DateTime.UtcNow && dc.EndDate == null)
                .ToList();

            foreach (var collaboration in itemUnderCollaboration)
            {
                EndCollaboration(collaboration, CollaborationChangeReason.TimeExpired);
            }
        }

        /// <summary>
        /// Send notification to super users if the automatic termination of collaboration fails
        /// </summary>
        /// <param name="itemUnderCollaboration">The item where the collaboration has not ended</param>
        public void AlertSuperUsersOfFailure()
        {
            var superUsers = GetRepository<User>().Get(u => u.SuperUser);

            foreach (var superUser in superUsers)
            {
                m_collaborationMailSender
                    .NotifyOfAutomaticCollaborationEndFailure(superUser);
            }
        }

        /// <summary>
        /// Ends the collaboration in the CMS
        /// </summary>
        /// <param name="documentCollaborations">List of collaborations to update in the database</param>
        public void EndCollaboration(DocumentCollaboration documentCollaboration, CollaborationChangeReason reason)
        {
            var collaborationRepository = GetRepository<DocumentCollaboration>();
            using (var transaction = collaborationRepository.BeginTransaction())
            {
                try
                {
                    documentCollaboration.Revision.SetToDraft();
                    documentCollaboration.EndDate = DateTime.UtcNow;
                    collaborationRepository.Save(documentCollaboration);
                    transaction.Commit();
                    m_collaborationMailSender
                        .SetDocumentCollaboration(documentCollaboration)
                        .SetReason(reason)
                        .Send();
                }
                catch (SmtpException exception)
                {
                    HandleException(
                        "An error occured whilst sending mail. Collaboration has been successfully ended.",
                        exception);
                }
                catch (Exception exception)
                {
                    transaction.Rollback();
                    HandleException(
                        string.Format("An error occurred while ending collaboration {0}.", documentCollaboration.Id),
                        exception);
                }
            }
        }

        /// <summary>
        /// Send a message to a collaborator that the originator wishes to end the collaboration
        /// </summary>
        public void NotifyIntensionToStopCollabotation(
            DocumentCollaboration documentCollaboration,
            CollaborationChangeReason reason,
            User userCheckedOutTo)
        {
            m_collaborationMailSender
                .SetDocumentCollaboration(documentCollaboration)
                .SetReason(reason)
                .SetCheckedOutUser(userCheckedOutTo)
                .Send();
        }

        /// <summary>
        /// Factory method that creates the collaboration
        /// </summary>
        /// <param name="endDate"></param>
        /// <param name="revision"></param>
        /// <param name="collaborators"></param>
        /// <returns></returns>
        private static DocumentCollaboration CreateCollaboration(
            DateTime endDate,
            Revision revision,
            IEnumerable<Collaborator> collaborators)
        {
            var collaboration = new DocumentCollaboration(endDate, revision);
            collaboration.Revision.SetToUnderCollaboration();
            AddCollaboratorsToCollaboration(collaborators, collaboration);
            return collaboration;
        }

        /// <summary>
        /// Adds the collaborators to the collaboration
        /// </summary>
        /// <param name="collaborators"></param>
        /// <param name="collaboration"></param>
        private static void AddCollaboratorsToCollaboration(
            IEnumerable<Collaborator> collaborators,
            DocumentCollaboration collaboration)
        {
            foreach (var collaborator in collaborators)
            {
                collaboration.Collaborators.Add(collaborator);
            }
        }

        /// <summary>
        /// Initiates the collaboration in the CMS
        /// </summary>
        /// <param name="collaboration">Collaboration to be initiated</param>
        /// <param name="message">The optional message to send to the Collaborators.</param>
        private void InitiateCollaboration(DocumentCollaboration collaboration, string message)
        {
            var collaborationRepository = GetRepository<DocumentCollaboration>();
            using (var transaction = collaborationRepository.BeginTransaction())
            {
                try
                {
                    collaborationRepository.Save(collaboration);
                    m_collaborationMailSender
                        .SetDocumentCollaboration(collaboration)
                        .SetReason(CollaborationChangeReason.NewCollaboration)
                        .SetMessage(message)
                        .Send();
                    transaction.Commit();
                }
                catch (SmtpException smtpException)
                {
                    transaction.Rollback();
                    HandleException("An error occurred attempting to send email notifications.", smtpException);
                }
                catch (Exception exception)
                {
                    transaction.Rollback();
                    HandleException("An error occurred while starting the collaboration.", exception);
                }
            }
        }

        /// <summary>
        /// Helper function to handle exceptions thrown during system actions.  Logs the error in the database and returns and application exception message to be shown to the user
        /// </summary>
        /// <param name="applicationExceptionMessage"></param>
        /// <param name="causeOfError"></param>
        private void HandleException(string applicationExceptionMessage, Exception causeOfError)
        {
            var errorId = m_logger.LogUnhandledException(causeOfError);
            const string errorMessageBody =
                "{0} If the problem persists please contact system support. Error Reference: {1}.";
            throw new ApplicationException(string.Format(errorMessageBody, applicationExceptionMessage, errorId));
        }

        /// <summary>
        /// Ensures the values for starting a collaboration are valid
        /// </summary>
        /// <param name="endDate">End date of collaboration to be validated</param>
        /// <param name="revision">Revision to be validated</param>
        /// <param name="collaborators">Collaborators to be validated</param>
        private static void ValidateStartCollaborationParameters(
            DateTime endDate,
            Revision revision,
            IEnumerable<Collaborator> collaborators)
        {
            if (endDate.Date < DateTime.UtcNow.Date)
            {
                throw new ArgumentException("Collaboration cannot be set to end before today", "endDate");
            }

            if (revision == null)
            {
                throw new ArgumentNullException("revision");
            }

            if (revision.Status != RevisionStatus.Draft)
            {
                throw new ArgumentException("Revision must be in draft to start collaboration", "revision");
            }

            if (collaborators == null)
            {
                throw new ArgumentNullException("collaborators");
            }

            if (!collaborators.Any())
            {
                throw new ArgumentException("Cannot start collaboration without collaborators", "collaborators");
            }

            var numberOfDuplicatedCollaborators = collaborators.GroupBy(collaborator => collaborator.User.Id)
                .Count(x => x.Count() > 1);

            if (numberOfDuplicatedCollaborators > 0)
            {
                throw new ArgumentException("The list of collaborators contains duplicates", "collaborators");
            }
        }

        /// <summary>
        /// Raises a new comment sheet revision. Creates a comment sheet if one does not already exist.
        /// </summary>
        /// <param name="changeProposal">The change proposal the comment sheet is for.</param>
        /// <param name="raisingUser">The user raising the comment sheet.</param>
        /// <param name="classification">The classification for the comment sheet.</param>
        /// <param name="releasability">The releasability of the comment sheet.</param>
        /// <param name="sharePointContext">Context to use when working with SharePoint.</param>
        /// <returns>ID of the comment sheet the comment sheet revision belongs to.</returns>
        public int RaiseCommentSheet(
            ChangeProposal changeProposal,
            User raisingUser,
            Classification classification,
            Releasability releasability,
            ClientContext sharePointContext)
        {
            var commentSheetType = GetRepository<CapabilityTeamDocumentType>().GetCommentSheetType();

            return GenerateNewCommentSheet(
                commentSheetType,
                changeProposal,
                raisingUser,
                classification,
                releasability,
                sharePointContext,
                CommentSheetContentType.CONTENT_TYPE_ID);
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
        /// <returns>ID of the comment sheet the comment sheet revision belongs to.</returns>
        private int GenerateNewCommentSheet(
            CapabilityTeamDocumentType commentSheetType,
            ChangeProposal changeProposal,
            User raisingUser,
            Classification classification,
            Releasability releasability,
            ClientContext sharePointContext,
            string contentTypeId)
        {
            var group = changeProposal.SubmittedTo() as CapabilityTeam;

            var commentSheetRevision = changeProposal.RaiseCommentSheet(
                raisingUser.GetParticipatingEntity(),
                group.CurrentMeeting,
                classification,
                releasability,
                commentSheetType);

            GetRepository<ChangeProposal>().Save(changeProposal);
            var commentSheet = commentSheetRevision.Document;

            var docxFileType = GetRepository<FileType>().GetDocx();

            var escapedFilename =
                SharePointFilenameValidator.GetValidSharePointFilename(commentSheetRevision.DocumentNumberForRevision);
            var file = new File(escapedFilename, docxFileType, raisingUser);
            commentSheetRevision.AttachFile(file);

            var documentCreator = new WordprocessingCreator(sharePointContext, contentTypeId, commentSheetRevision);

            GetRepository<ChangeProposal>().Save(changeProposal);

            var sharePointDraftCreator = new SharePointDraftCreator(sharePointContext, m_logger);
            sharePointDraftCreator.SaveDraft(commentSheetRevision, documentCreator.GenerateStream(), docxFileType);

            return commentSheet.Id;
        }

        /// <summary>
        /// Raises a new comment sheet revision for a multi document.
        /// Creates a comment sheet if one does not already exist.
        /// </summary>
        /// <param name="multiGroupBase">The multi document group the comment sheet is for.</param>
        /// <param name="raisingUser">The user raising the comment sheet.</param>
        /// <param name="classification">The classification for the comment sheet.</param>
        /// <param name="releasability">The releasability of the comment sheet.</param>
        /// <param name="sharePointContext">Context to use when working with SharePoint.</param>
        /// <returns>ID of the comment sheet the comment sheet revision belongs to.</returns>
        public int RaiseMultiLinkCommentSheet(
            ChangeProposalGroupBase multiGroupBase,
            User raisingUser,
            Classification classification,
            Releasability releasability,
            ClientContext sharePointContext)
        {
            var commentSheetType = GetRepository<CapabilityTeamDocumentType>().GetCommentSheetType();

            return GenerateNewMultiLinkCommentSheet(
                commentSheetType,
                multiGroupBase,
                raisingUser,
                classification,
                releasability,
                sharePointContext,
                CommentSheetContentType.CONTENT_TYPE_ID);
        }

        /// <summary>
        /// Raises a new comment sheet revision for a multi document.
        /// Creates a comment sheet if one does not already exist.
        /// </summary>
        /// <param name="commentSheetType">Should always be the comment sheet type.</param>
        /// <param name="multiGroupBase">The multi document group the comment sheet is for.</param>
        /// <param name="raisingUser">The user raising the comment sheet.</param>
        /// <param name="classification">The classification for the comment sheet.</param>
        /// <param name="releasability">The releasability of the comment sheet.</param>
        /// <param name="sharePointContext">Context to use when working with SharePoint.</param>
        /// <param name="contentTypeId">The SharePoint content type for a comment sheet.</param>
        /// <returns>ID of the comment sheet the comment sheet revision belongs to.</returns>
        private int GenerateNewMultiLinkCommentSheet(
            CapabilityTeamDocumentType commentSheetType,
            ChangeProposalGroupBase multiGroupBase,
            User raisingUser,
            Classification classification,
            Releasability releasability,
            ClientContext sharePointContext,
            string contentTypeId)
        {
            var commentSheetRevision = multiGroupBase.RaiseCommentSheet(
                raisingUser.GetParticipatingEntity(),
                multiGroupBase.Group.CurrentMeeting,
                classification,
                releasability,
                commentSheetType);

            GetRepository<ChangeProposalGroupBase>().Save(multiGroupBase);
            var commentSheet = commentSheetRevision.Document;

            var docxFileType = GetRepository<FileType>().GetDocx();

            var escapedFilename =
                SharePointFilenameValidator.GetValidSharePointFilename(commentSheetRevision.DocumentNumberForRevision);
            var file = new File(escapedFilename, docxFileType, raisingUser);
            commentSheetRevision.AttachFile(file);

            var documentCreator = new WordprocessingCreator(sharePointContext, contentTypeId, commentSheetRevision);

            GetRepository<ChangeProposalGroupBase>().Save(multiGroupBase);

            var sharePointDraftCreator = new SharePointDraftCreator(sharePointContext, m_logger);
            sharePointDraftCreator.SaveDraft(commentSheetRevision, documentCreator.GenerateStream(), docxFileType);

            return commentSheet.Id;
        }

        /// <summary>
        /// Generates a new AC322 document from the details provided
        /// </summary>
        /// <param name="details">Details of the new document</param>
        public Ac322Document GenerateNewAc322Document(NewAc322Details details, ClientContext sharePointContext)
        {
            var ac322Document = GenerateNewAc322Document(details);

            var revision = ac322Document.GetUnpublishedRevision();
            var fileType = GetFileTypeForTemplateType(details.TemplateType);

            var escapedFilename =
                SharePointFilenameValidator.GetValidSharePointFilename(revision.DocumentNumberForRevision);
            var file = new File(escapedFilename, fileType, details.DocumentCreator);
            revision.AttachFile(file);

            var paperCreator = default(TemplateCreatorBase);
            if (details.TemplateType == null || details.TemplateType == TemplateType.Document)
            {
                paperCreator = new Ac322DocumentCreator(
                    sharePointContext,
                    Ac322ContentType.CONTENT_TYPE_ID,
                    details,
                    revision,
                    m_imsHeaderLogoService);
            }
            else if (details.TemplateType == TemplateType.Spreadsheet)
            {
                paperCreator = new SpreadsheetCreator(
                    sharePointContext,
                    Ac322SpreadsheetContentType.CONTENT_TYPE_ID,
                    revision);
            }
            else
            {
                throw new NotImplementedException("Template type is not implemented.");
            }

            GetRepository<Ac322Document>().Save(ac322Document);

            var sharePointDraftCreator = new SharePointDraftCreator(sharePointContext, m_logger);
            sharePointDraftCreator.SaveDraft(revision, paperCreator.GenerateStream(), fileType);

            return ac322Document;
        }

        /// <summary>
        /// Creates a new AC322 document using the details provided
        /// </summary>
        /// <param name="details">Details of the new document</param>
        /// <returns>New AC322 document</returns>
        public Ac322Document GenerateNewAc322Document(NewAc322Details details)
        {
            var documentNumberGenerator = new Ac322DocumentNumberGenerator(m_unitOfWork)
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
                details.DocumentCreator.GetParticipatingEntity(),
                ac322DocumentType)
            {
                Title = details.Title,
                SourceSubstructure = details.SourceSubstructure,
                ActionOfficer = details.ActionOfficer,
                EndOfCommentOrSilence = details.EndOfCommentOrSilence,
                FrenchTranslationRequired = details.FrenchTranslationRequired,
                Remarks = details.Remarks,
                Addressee = details.Addressee,
                ActionType = details.ActionType,
                ActionSheetRequired = details.ActionSheetRequired
            };

            ac322Document.NewRevision(details.Classification, details.Releasability);
            var repository = GetRepository<Ac322Document>();
            repository.Save(ac322Document);

            return ac322Document;
        }

        /// <summary>
        /// Generates a new IMSTAM document in the database
        /// </summary>
        /// <param name="documentDetails">Details of the IMS document to be generated</param>
        /// <returns>New IMSTAM document</returns>
        public ImstamDocument GenerateNewImstamDocument(NewImsDetails details)
        {
            var documentNumberGenerator = new ImstamDocumentNumberGenerator(m_unitOfWork)
            {
                Year = details.Year
            };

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
                details.DocumentCreator.GetParticipatingEntity(),
                imstamDocumentType)
            {
                Title = details.Title,
                ActionOfficer = details.ActionOfficer,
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
        /// Retrieves the NHQC3S group
        /// </summary>
        /// <returns></returns>
        private Group GetNhqc3sGroup()
        {
            var groupRepository = GetRepository<Group>();
            var nhqc3sGroup = groupRepository.GetNhqc3s();
            return nhqc3sGroup;
        }

        /// <summary>
        /// Generates a new IMSTAM document in the database and SharePoint
        /// </summary>
        /// <param name="documentDetails"></param>
        /// <param name="sharePointContext"></param>
        /// <returns></returns>
        public ImstamDocument GenerateNewImstamDocument(NewImsDetails details, ClientContext sharePointContext)
        {
            var imstamDocument = GenerateNewImstamDocument(details);

            var revision = imstamDocument.GetUnpublishedRevision();
            var fileType = GetRepository<FileType>().GetDocx();

            var escapedFilename =
                SharePointFilenameValidator.GetValidSharePointFilename(revision.DocumentNumberForRevision);
            var file = new File(escapedFilename, fileType, details.DocumentCreator);
            revision.AttachFile(file);

            var paperCreator = new WordprocessingCreator(
                sharePointContext,
                ImstamDocumentContentType.CONTENT_TYPE_ID,
                revision);

            GetRepository<ImstamDocument>().Save(imstamDocument);

            var sharePointDraftCreator = new SharePointDraftCreator(sharePointContext, m_logger);
            sharePointDraftCreator.SaveDraft(
                revision,
                paperCreator.GenerateStream(),
                GetRepository<FileType>().GetDocx());

            return imstamDocument;
        }

        /// <summary>
        /// Generate a new AC322 Extension document, from either a template or a duplicate file.
        /// </summary>
        /// <param name="details">Details of the new document</param>
        /// <param name="sharePointContext">The sharepoint context to access the sharepoint system</param>
        /// <returns>New AC322 Extension document, from either a template or a duplicate file</returns>
        public Ac322Document GenerateNewAc322Extension(
            NewAc322ExtensionDetails details,
            ClientContext sharePointContext,
            SystemUser currentUser)
        {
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
            SystemUser currentUser)
        {
            var returnDocument = default(Ac322Document);
            var repo = GetRepository<Ac322Document>();
            var baseDocument = repo.Get(details.BaseDocumentId);

            var ac322Document = ConstructAc322Extension(details, baseDocument);
            var connector = new DocumentSharePointConnector(sharePointContext, m_unitOfWork, m_logger);
            var sharePointFile = connector.GetDraftRevisionFile(baseDocument.GetLatestRevision());
            var sharePointStream = sharePointFile.OpenBinaryStream();
            sharePointContext.Load(sharePointFile);
            sharePointContext.ExecuteQuery();
            var stream = sharePointStream.Value;

            using (var transaction = repo.BeginTransaction())
            {
                try
                {
                    ac322Document.NewRevision(details.Classification, details.Releasability);
                    repo.Save(ac322Document);

                    var revision = ac322Document.GetUnpublishedRevision();
                    var fileType = GetRepository<FileType>().GetDocx();

                    var escapedFilename =
                        SharePointFilenameValidator.GetValidSharePointFilename(revision.DocumentNumberForRevision);
                    var file = new File(
                        escapedFilename,
                        fileType,
                        details.DocumentCreator);
                    revision.AttachFile(file);

                    var result = new GenerateDocumentResult(file, stream);
                    repo.Save(ac322Document);

                    var sharePointDraftCreator = new SharePointDraftCreator(sharePointContext, m_logger);
                    sharePointDraftCreator.SaveDraft(
                        revision,
                        stream,
                        GetRepository<FileType>().GetDocx());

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
                var fileType = GetRepository<FileType>().GetDocx();

                var escapedFilename =
                    SharePointFilenameValidator.GetValidSharePointFilename(revision.DocumentNumberForRevision);
                var file = new File(escapedFilename, fileType, details.DocumentCreator);
                revision.AttachFile(file);
                var paperCreator = default(WordprocessingCreator);
                if (ac322Document.SubType == Ac322DocumentSubType.ActionSheet)
                {
                    paperCreator = new WordprocessingCreator(
                        sharePointContext,
                        ActionSheetContentType.CONTENT_TYPE_ID,
                        revision);
                }
                else
                {
                    paperCreator = new Ac322DocumentCreator(
                        sharePointContext,
                        Ac322ContentType.CONTENT_TYPE_ID,
                        details,
                        revision,
                        m_imsHeaderLogoService);
                }

                var result = new GenerateDocumentResult(file, paperCreator.GenerateStream());
                repo.Save(ac322Document);

                var sharePointDraftCreator = new SharePointDraftCreator(sharePointContext, m_logger);
                sharePointDraftCreator.SaveDraft(
                    revision,
                    paperCreator.GenerateStream(),
                    GetRepository<FileType>().GetDocx());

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
                    id = ActionSheetContentType.CONTENT_TYPE_ID;
                    break;
                default:
                    id = Ac322ContentType.CONTENT_TYPE_ID;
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
            var repo = GetRepository<Ac322Document>();
            var baseDocument = repo.Get(details.BaseDocumentId);
            var ac322Document = ConstructAc322Extension(details, baseDocument);

            ac322Document.NewRevision(details.Classification, details.Releasability);
            repo.Save(ac322Document);

            return ac322Document;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="documentDetails"></param>
        /// <returns></returns>
        public ImsDocument GenerateNewExternalImsDocument(NewExternalImsDocumentDetails details)
        {
            var imsDocument = CreateExternalDocumentFromDetails(details);

            imsDocument.Title = details.Title;
            imsDocument.ActionOfficer = details.ActionOfficer;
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
            var mcmDocument = new McmDocument(
                details.Year,
                GetNhqc3sGroup(), // Substructure for MCM documents is always NHQC3S.
                details.DocumentCreator,
                details.DocumentNumber,
                details.DocumentCreator.GetParticipatingEntity(),
                GetRepository<ImsDocumentType>().GetMcmDocumentType())
            {
                Title = details.Title,
                ActionOfficer = details.ActionOfficer,
                FrenchTranslationRequired = details.FrenchTranslationRequired,
                Remarks = details.Remarks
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
            var mcmDocument = GenerateNewMcmDocument(details);

            var revision = mcmDocument.GetUnpublishedRevision();
            var fileType = GetRepository<FileType>().GetDocx();

            var escapedFilename = SharePointFilenameValidator.GetValidSharePointFilename(
                revision.DocumentNumberForRevision);
            var file = new File(escapedFilename, fileType, details.DocumentCreator);
            revision.AttachFile(file);

            var contentTypeId = GetImsContentTypeId(mcmDocument.Type);
            var paperCreator = new WordprocessingCreator(sharePointContext, contentTypeId, revision);

            GetRepository<McmDocument>().Save(mcmDocument);

            var sharePointDraftCreator = new SharePointDraftCreator(sharePointContext, m_logger);
            sharePointDraftCreator.SaveDraft(
                revision,
                paperCreator.GenerateStream(),
                GetRepository<FileType>().GetDocx());

            return mcmDocument;
        }

        /// <summary>
        /// Creates the correct IMS document from the details provided
        /// </summary>
        /// <param name="details">Details of the document</param>
        /// <returns>New IMS document</returns>
        private ImsDocument CreateExternalDocumentFromDetails(NewExternalImsDocumentDetails details)
        {
            var imsDocument = default(ImsDocument);
            var nhqc3sGroup = GetNhqc3sGroup();

            var documentTypeRepository = GetRepository<ImsDocumentType>();

            switch (details.NewDocumentType)
            {
                case NewExternalImsDocumentType.IMSM:
                    imsDocument = new ImsmDocument(
                        details.Year,
                        nhqc3sGroup,
                        details.DocumentCreator,
                        details.DocumentNumber,
                        details.DocumentCreator.GetParticipatingEntity(),
                        documentTypeRepository.GetImsmDocumentType());
                    break;
                case NewExternalImsDocumentType.IMSWM:
                    imsDocument = new ImswmDocument(
                        details.Year,
                        nhqc3sGroup,
                        details.DocumentCreator,
                        details.DocumentNumber,
                        details.DocumentCreator.GetParticipatingEntity(),
                        documentTypeRepository.GetImswmDocumentType());
                    break;
            }

            return imsDocument;
        }

        /// <summary>
        /// Generates a new MCM,IMSWM or IMSM document in the database and SharePoint
        /// </summary>
        /// <param name="documentDetails">Details of the document</param>
        /// <param name="sharePointContext">SharePoint context to use in store document to SharePoint</param>
        /// <returns>New Ims document</returns>
        public ImsDocument GenerateNewExternalImsDocument(
            NewExternalImsDocumentDetails details,
            ClientContext sharePointContext)
        {
            var imsDocument = GenerateNewExternalImsDocument(details);

            var revision = imsDocument.GetUnpublishedRevision();
            var fileType = GetRepository<FileType>().GetDocx();

            var escapedFilename =
                SharePointFilenameValidator.GetValidSharePointFilename(revision.DocumentNumberForRevision);
            var file = new File(escapedFilename, fileType, details.DocumentCreator);
            revision.AttachFile(file);

            var contentTypeId = GetImsContentTypeId(imsDocument.Type);
            var paperCreator = new WordprocessingCreator(sharePointContext, contentTypeId, revision);

            GetRepository<ImsDocument>().Save(imsDocument);

            var sharePointDraftCreator = new SharePointDraftCreator(sharePointContext, m_logger);
            sharePointDraftCreator.SaveDraft(
                revision,
                paperCreator.GenerateStream(),
                GetRepository<FileType>().GetDocx());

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
                contentTypeId = McmDocumentContentType.CONTENT_TYPE_ID;
            }
            else if (documentType.Id == GetRepository<ImsDocumentType>().GetImswmDocumentType().Id)
            {
                contentTypeId = ImswmDocumentContentType.CONTENT_TYPE_ID;
            }
            else if (documentType.Id == GetRepository<ImsDocumentType>().GetImsmDocumentType().Id)
            {
                contentTypeId = ImsmDocumentContentType.CONTENT_TYPE_ID;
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
            var documentNumberGenerator = new Nhqc3sDocumentNumberGenerator(m_unitOfWork)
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
                details.DocumentCreator.GetParticipatingEntity(),
                nhqc3SDocumentType)
            {
                Title = details.Title,
                ActionOfficer = details.ActionOfficer,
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
            var nhqc3sDocument = GenerateNewNhqc3sDocument(details);

            var revision = nhqc3sDocument.GetUnpublishedRevision();
            var fileType = GetFileTypeForTemplateType(details.TemplateType);

            var escapedFilename =
                SharePointFilenameValidator.GetValidSharePointFilename(revision.DocumentNumberForRevision);
            var file = new File(escapedFilename, fileType, details.DocumentCreator);
            revision.AttachFile(file);

            var paperCreator = default(TemplateCreatorBase);
            if (details.TemplateType == null || details.TemplateType == TemplateType.Document)
            {
                paperCreator = new WordprocessingCreator(
                    sharePointContext,
                    Nhqc3sDocumentContentType.CONTENT_TYPE_ID,
                    revision);
            }
            else if (details.TemplateType == TemplateType.Spreadsheet)
            {
                paperCreator = new SpreadsheetCreator(
                    sharePointContext,
                    Nhqc3sDocumentSpreadsheetContentType.CONTENT_TYPE_ID,
                    revision);
            }
            else
            {
                throw new NotImplementedException("Template type is not implemented.");
            }

            GetRepository<Nhqc3sDocument>().Save(nhqc3sDocument);

            var sharePointDraftCreator = new SharePointDraftCreator(sharePointContext, m_logger);
            sharePointDraftCreator.SaveDraft(revision, paperCreator.GenerateStream(), fileType);

            return nhqc3sDocument;
        }

        public Ac322Document ConstructAc322Extension(NewAc322ExtensionDetails details, Ac322Document baseDocument)
        {
            var documentNumberGenerator = new Ac322ExtensionNumberGenerator(m_unitOfWork)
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
                details.DocumentCreator.GetParticipatingEntity(),
                ac322DocumentType,
                default(int),
                baseDocument)
            {
                Title = details.Title,
                SourceSubstructure = details.SourceSubstructure,
                ActionOfficer = details.ActionOfficer,
                EndOfCommentOrSilence = details.EndOfCommentOrSilence,
                FrenchTranslationRequired = details.FrenchTranslationRequired,
                Remarks = details.Remarks,
                Addressee = details.Addressee,
                ActionType = details.ActionType,
                ActionSheetRequired = details.ActionSheetRequired,
            };

            return ac322Document;
        }

        /// <summary>
        /// Generates a new presentation.
        /// </summary>
        /// <param name="newDocumentDetails">Details of the document to create</param>
        /// <param name="sharePointContext">The context to use when communicating with SharePoint.</param>
        public int GenerateNewPresentation(DocumentModel newDocumentDetails, ClientContext sharePointContext)
        {
            var presentationType = GetRepository<PaperDocumentType>().GetPresentationType();
            newDocumentDetails.TemplateType = TemplateType.Presentation;

            return GenerateNewPaper(
                presentationType,
                newDocumentDetails,
                sharePointContext,
                PresentationContentType.CONTENT_TYPE_ID);
        }

        /// <summary>
        /// Creates a new presentation.
        /// </summary>
        /// <param name="newDocumentDetails">Details of the new presentation.</param>
        /// <returns>CMS database ID of the new document.</returns>
        /// <remarks>No document is produced in SharePoint.</remarks>
        public int CreateNewPresentation(DocumentModel newDocumentDetails)
        {
            m_documentModel = newDocumentDetails;

            var presentationPaperType = GetRepository<PaperDocumentType>().GetPresentationType();
            var paper = BuildDomainModel(presentationPaperType);
            GetRepository<Paper>().Save(paper);

            return paper.Id;
        }
    }
}
