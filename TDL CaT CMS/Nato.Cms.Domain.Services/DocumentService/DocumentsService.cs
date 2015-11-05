using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Mail;
using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using User = Nato.Cms.Models.Domain.User;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Service for documents
    /// </summary>
    public class DocumentsService
    {
        private readonly UnitOfWork m_unitOfWork;
        private readonly ChangeProposalNumberBuilder m_proposalNumberBuilder;
        private DocumentModel m_documentModel;
        private readonly INotificationService m_notificationService;
        private ILogger m_logger;

        public DocumentsService(UnitOfWork unitOfWork, INotificationService notificationService, ILogger logger)
        {
            m_notificationService = notificationService;
            m_unitOfWork = unitOfWork;
            m_proposalNumberBuilder = new ChangeProposalNumberBuilder(unitOfWork);
            m_logger = logger;
        }

        /// <summary>
        /// Gets the next document number for a working or information paper.
        /// </summary>
        /// <param name="documentType">The type of document to get the number for.</param>
        /// <param name="meeting">The meeting the document is against.</param>
        /// <param name="originatior">The originator of the document.</param>
        /// <returns>Next document number for the passed parameters.</returns>
        public string NextWorkingInformationPaperNumber(PaperDocumentType documentType, Meeting meeting,
            DocumentOwner originatior)
        {
            if (documentType.Id == GetRepository<PaperDocumentType>().GetWorkingPaperType().Id)
            {
                return NextWorkingPaperNumber(meeting, originatior);
            }
            if (documentType.Id == GetRepository<PaperDocumentType>().GetInformationPaperType().Id)
            {
                return NextInformationPaperNumber(meeting, originatior);
            }

            throw new NotImplementedException("Document type is not implemented.");
        }

        /// <summary>
        /// Gets the next information paper number for the current meeting/owner.
        /// </summary>
        /// <param name="meeting">The meeting the working paper is for.</param>
        /// <param name="originator">The owner of the document.</param>
        /// <returns>The next number to be used for a working paper.</returns>
        public string NextInformationPaperNumber(Meeting meeting, DocumentOwner originator)
        {
            var informationPaperType = GetRepository<PaperDocumentType>().GetInformationPaperType();
            return CreatePaperNumber(meeting, originator, informationPaperType);
        }

        /// <summary>
        /// Gets the next working paper number for the current meeting/owner.
        /// </summary>
        /// <param name="meeting">The meeting the working paper is for.</param>
        /// <param name="originator">The owner of the document.</param>
        /// <returns>The next number to be used for a working paper.</returns>
        public string NextWorkingPaperNumber(Meeting meeting, DocumentOwner originator)
        {
            var workingPaperType = GetRepository<PaperDocumentType>().GetWorkingPaperType();
            return CreatePaperNumber(meeting, originator, workingPaperType);
        }

        private string CreatePaperNumber(Meeting meeting, DocumentOwner originator,
            PaperDocumentType paperType)
        {
            var nextPaperNumber = GetNextPaperSequenceNumber(meeting, originator, paperType);
            var documentNumberPrefix = string.Format("{0}-{1}-M{2:00}-{3}{4:00}",
                meeting.Group.DocumentPrefix,
                originator.Abbreviation,
                meeting.Number,
                paperType.PaperTypeAbbreviaton,
                nextPaperNumber);

            return documentNumberPrefix;
        }

        /// <summary>
        /// Gets the next number for the specified paper type
        /// </summary>
        /// <param name="meeting"></param>
        /// <param name="originator"></param>
        /// <param name="paperType"></param>
        /// <returns></returns>
        private int GetNextPaperSequenceNumber(Meeting meeting, DocumentOwner originator,
            PaperDocumentType paperType)
        {
            var currentPaperNumber = GetRepository<Document>().Get(document =>
                document.Type.Id == paperType.Id
                && document.Originator.Id == originator.Id
                && document.Revisions.Count(revision => revision.Meeting.Id == meeting.Id && revision.RevisionNumber == 0) > 0)
                .Count();

            return currentPaperNumber + 1;
        }

        public string NewChangeProposalNumber(ChangeProposalType type, ConfigurationItem configurationItem, Meeting meeting, DocumentOwner origingator, MultiDocumentGroup multiDocumentGroup = default(MultiDocumentGroup))
        {
            var newCpNumber = m_proposalNumberBuilder.GetChangeProposalDocumentNumber(
                type, configurationItem, origingator, meeting, multiDocumentGroup);

            return newCpNumber;
        }

        /// <summary>
        /// Generates a new document model
        /// </summary>
        /// <param name="document">Details of the document to create</param>
        public int GenerateNewInformationPaper(DocumentModel newDocumentDetails, ClientContext sharePointContext)
        {
            var informationPaperType =
                GetRepository<PaperDocumentType>().GetInformationPaperType();

            return GenerateNewPaper(informationPaperType, newDocumentDetails, sharePointContext, SharePointContentTypes.INFORMATION_PAPER);
        }

        private Paper BuildDomainModel(PaperDocumentType paperType)
        {

            var documentNumber = CreatePaperNumber(m_documentModel.Meeting, m_documentModel.Author.GetParticipatingEntity(), paperType);

            var informationPaper = new Paper(documentNumber, m_documentModel.Author.GetParticipatingEntity(), paperType) { Title = m_documentModel.Title };
            informationPaper.NewRevision(m_documentModel.Meeting, m_documentModel.Classification, m_documentModel.Releasability);
            return informationPaper;
        }


        public int GenerateNewWorkingPaper(DocumentModel newDocumentDetails, ClientContext sharePointContext)
        {
            var workingPaperType =
            GetRepository<PaperDocumentType>().GetWorkingPaperType();
            return GenerateNewPaper(workingPaperType, newDocumentDetails, sharePointContext, SharePointContentTypes.WORKING_PAPER);
        }

        public int CreateNewWorkingPaper(DocumentModel newDocumentDetails)
        {
            m_documentModel = newDocumentDetails;

            var workingPaperType = GetRepository<PaperDocumentType>().GetWorkingPaperType();
            var paper = BuildDomainModel(workingPaperType);
            GetRepository<Paper>().Save(paper);

            return paper.Id;
        }

        public int CreateNewInformationPaper(DocumentModel newDocumentDetails)
        {
            m_documentModel = newDocumentDetails;

            var informationPaperType = GetRepository<PaperDocumentType>().GetInformationPaperType();
            var paper = BuildDomainModel(informationPaperType);
            GetRepository<Paper>().Save(paper);

            return paper.Id;
        }

        private int GenerateNewPaper(PaperDocumentType type, DocumentModel newDocumentDetails,
            ClientContext sharePointContext, SharePointContentTypes contentType)
        {
            m_documentModel = newDocumentDetails;


            var paper = BuildDomainModel(type);
            var revision = paper.GetUnpublishedRevision();
            var fileType = GetRepository<FileType>().GetDocx();

            var file = new Models.Domain.File(revision.DocumentNumberForRevision, fileType, m_documentModel.Author);
            revision.AttachFile(file);

            var paperCreator = new BaseDocumentCreator(sharePointContext,
                  contentType, paper);

            var result = new GenerateDocumentResult(file, paperCreator.GenerateDocumentStream());

            GetRepository<Paper>().Save(paper);

            var sharePointDraftCreator = new SharePointDraftCreator(sharePointContext);
            sharePointDraftCreator.SaveDraft(revision, paperCreator.GenerateDocumentStream(), GetRepository<FileType>().GetDocx());

            return paper.Id;
        }

        public int GenerateNewChangeProposal(ChangeProposalModel changeProposalDetails, ClientContext sharePointContext)
        {

            var changeProposalType = GetRepository<CapabilityTeamDocumentType>().GetChangeProposalType();
            var cpLongNumber = NewChangeProposalNumber(changeProposalDetails.ChangeProposalType, changeProposalDetails.ConfigurationItem,
                changeProposalDetails.Meeting, changeProposalDetails.Author.GetParticipatingEntity(), changeProposalDetails.MultiDocumentGroup);

            var cpNumber = m_proposalNumberBuilder.GetNextChangeProposalNumber(changeProposalDetails.ConfigurationItem, changeProposalDetails.Meeting);

            var changeProposal = new ChangeProposal(cpLongNumber, changeProposalDetails.Author.GetParticipatingEntity(),
                changeProposalDetails.ConfigurationItem, cpNumber, changeProposalType);

            changeProposal.NewRevision(changeProposalDetails.Meeting, changeProposalDetails.Classification, changeProposalDetails.Releasability);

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
                        m_proposalNumberBuilder.GetNextMultiLinkNumber(changeProposalDetails.Meeting.Group);
                    var newDocumentGroup = new MultiDocumentGroup(changeProposalDetails.Meeting.Group, nextDocumentGroupNumber);
                    changeProposal.ChangeProposalGroup = newDocumentGroup;
                }
            }

            var changeProposalCreator = DocumentCreatorFactory.GetChangeProposalDocumentCreator(
                  sharePointContext, changeProposal);

            var revision = changeProposal.GetUnpublishedRevision();
            var fileType = GetRepository<FileType>().GetDocx();
            var file = new Models.Domain.File(revision.DocumentNumberForRevision, fileType, changeProposalDetails.Author);
            revision.AttachFile(file);

            GetRepository<ChangeProposal>().Save(changeProposal);

            var sharePointDraftCreator = new SharePointDraftCreator(sharePointContext);
            sharePointDraftCreator.SaveDraft(revision, changeProposalCreator.GenerateDocumentStream(), GetRepository<FileType>().GetDocx());

            return changeProposal.Id;
        }

        public int CreateNewChangeProposal(ChangeProposalModel changeProposalDetails)
        {
            var changeProposalType = GetRepository<CapabilityTeamDocumentType>().GetChangeProposalType();
            var cpLongNumber = NewChangeProposalNumber(changeProposalDetails.ChangeProposalType, changeProposalDetails.ConfigurationItem,
                changeProposalDetails.Meeting, changeProposalDetails.Author.GetParticipatingEntity(), changeProposalDetails.MultiDocumentGroup);

            var cpNumber = m_proposalNumberBuilder.GetNextChangeProposalNumber(changeProposalDetails.ConfigurationItem, changeProposalDetails.Meeting);

            var changeProposal = new ChangeProposal(cpLongNumber, changeProposalDetails.Author.GetParticipatingEntity(),
                changeProposalDetails.ConfigurationItem, cpNumber, changeProposalType);

            changeProposal.NewRevision(changeProposalDetails.Meeting, changeProposalDetails.Classification, changeProposalDetails.Releasability);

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
                        m_proposalNumberBuilder.GetNextMultiLinkNumber(changeProposalDetails.Meeting.Group);
                    var newDocumentGroup = new MultiDocumentGroup(changeProposalDetails.Meeting.Group, nextDocumentGroupNumber);
                    changeProposal.ChangeProposalGroup = newDocumentGroup;
                }
            }

            GetRepository<ChangeProposal>().Save(changeProposal);

            return changeProposal.Id;
        }


        private GenericRepository<TEntity> GetRepository<TEntity>() where TEntity : DataStoreEntityBase
        {
            return m_unitOfWork.GetRepository<TEntity>();
        }

        /// <summary>
        /// Starts a phase of a collaboration on a document revision
        /// </summary>
        /// <param name="endDate">End date for the collaboration</param>
        /// <param name="revision">Revision to be collaborated on</param>
        /// <param name="collaborators">People to collaborate on document</param>
        /// <returns>Created collaboration document</returns>
        public DocumentCollaboration StartCollaboration(DateTime endDate, Revision revision, IEnumerable<Collaborator> collaborators)
        {
            ValidateStartCollaborationParameters(endDate, revision, collaborators);
            var collaboration = CreateCollaboration(endDate, revision, collaborators);
            InitiateCollaboration(collaboration);
            return collaboration;
        }

        /// <summary>
        /// Stop collaboration for all documents that have exceeded the <see cref="DocumentCollaboration"/> TargetEndDate
        /// </summary>
        public void EndElapsedCollaborations()
        {
            var itemUnderCollaboration = default(DocumentCollaboration);
            try
            {
                var documentCollaboration =
                    GetRepository<DocumentCollaboration>().Get(dc => dc.TargetEndDate < DateTime.UtcNow && dc.EndDate == null);

                foreach (var collaboration in documentCollaboration)
                {
                    itemUnderCollaboration = collaboration;
                    EndCollaboration(collaboration);
                }
            }
            catch (Exception)
            {
                AlertSuperUsersOfFailure(itemUnderCollaboration);
                throw;
            }
        }

        /// <summary>
        /// Send notification to super users if the automatic termination of collaboration fails
        /// </summary>
        /// <param name="itemUnderCollaboration">The item where the collaboration has not ended</param>
        private void AlertSuperUsersOfFailure(DocumentCollaboration itemUnderCollaboration)
        {
            var superUsers = GetRepository<User>().Get(u => u.SuperUser);

            foreach (var superUser in superUsers)
            {
                var accounts = GetRepository<Account>().Get(g => g.User.Id == superUser.Id);

                foreach (var account in accounts)
                {
                    m_notificationService.SendNotification(
                        superUser,
                        account.Group,
                        Notification.Categories.Information,
                        string.Format("Automatic termination of collaboration failed for document: {0}",
                        itemUnderCollaboration.Revision.File.FullFileName),
                        "Documents",
                        "Document",
                        itemUnderCollaboration.Revision.Document.Id);
                }
            }
        }

        /// <summary>
        /// Ends the collaboration in the CMS
        /// </summary>
        /// <param name="documentCollaborations">List of collaborations to update in the database</param>
        private void EndCollaboration(DocumentCollaboration documentCollaboration)
        {
            var collaborationRepository = GetRepository<DocumentCollaboration>();
            using (var transaction = collaborationRepository.BeginTransaction())
            {
                try
                {
                    documentCollaboration.Revision.SetToDraft();
                    documentCollaboration.EndDate = DateTime.UtcNow;
                    collaborationRepository.Save(documentCollaboration);
                    SendStopCollaborationNotificationsToCollaborators(documentCollaboration);
                    transaction.Commit();
                }
                catch (Exception exception)
                {
                    transaction.Rollback();
                    HandleException(string.Format("An error occurred while ending collaboration {0}.", documentCollaboration.Id), exception);
                }
            }
        }

        /// <summary>
        /// Factory method that creates the collaboration
        /// </summary>
        /// <param name="endDate"></param>
        /// <param name="revision"></param>
        /// <param name="collaborators"></param>
        /// <returns></returns>
        private static DocumentCollaboration CreateCollaboration(DateTime endDate, Revision revision, IEnumerable<Collaborator> collaborators)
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
        private static void AddCollaboratorsToCollaboration(IEnumerable<Collaborator> collaborators, DocumentCollaboration collaboration)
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
        private void InitiateCollaboration(DocumentCollaboration collaboration)
        {
            var collaborationRepository = GetRepository<DocumentCollaboration>();
            using (var transaction = collaborationRepository.BeginTransaction())
            {
                try
                {
                    collaborationRepository.Save(collaboration);
                    SendStartCollaborationNotificationsToCollaborators(collaboration);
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
        /// Sends a notification to each of the collaborators of a document
        /// </summary>
        /// <param name="collaboration"></param>
        private void SendStartCollaborationNotificationsToCollaborators(DocumentCollaboration collaboration)
        {
            foreach (var collaborator in collaboration.Collaborators)
            {
                string notificationMessage =
                    string.Format(
                        @"You've been invited to collaborate on document: {0}. Collaboration on this document will end on the {1}. You have been allocated {2} access to the document.",
                        collaboration.Revision.Document.DocumentNumber, collaboration.TargetEndDate.ToLongDateString(),
                        GetDisplayTextForCollaborationRight(collaborator.CollaborationRight));

                m_notificationService.SendNotification(collaborator.User, collaboration.Revision.Meeting.Group,
                    Notification.Categories.Action,
                    notificationMessage, "Documents", "Document", collaboration.Revision.Document.Id);
            }
        }


        private void SendStopCollaborationNotificationsToCollaborators(DocumentCollaboration collaboration)
        {
            foreach (var collaborator in collaboration.Collaborators)
            {
                string notificationMessage =
                    String.Format(
                        @"Collaboration on document: {0} has ended. Collaboration on document has ended for the following reason: {1}",
                        collaboration.Revision.Document.DocumentNumber,
                        EnumHelper.GetValueDisplayName<CollaborationTermination>(CollaborationTermination.TimeExpired));

                m_notificationService.SendNotification(collaborator.User, collaboration.Revision.Meeting.Group,
                    Notification.Categories.Action,
                    notificationMessage, "Documents", "Document", collaboration.Revision.Document.Id);
            }
        }

        /// <summary>
        /// Gets the display text for the collaboration right
        /// </summary>
        /// <returns></returns>
        private string GetDisplayTextForCollaborationRight(CollaborationRight right)
        {

            var fieldInfo = right.GetType().GetField(right.ToString());

            var descriptionAttributes = fieldInfo.GetCustomAttributes(
                typeof(DisplayAttribute), false) as DisplayAttribute[];

            if (descriptionAttributes == null) return string.Empty;
            return (descriptionAttributes.Length > 0) ? descriptionAttributes[0].Name : right.ToString();

        }

        /// <summary>
        /// Helper function to handle exceptions thrown during system actions.  Logs the error in the database and returns and application exception message to be shown to the user 
        /// </summary>
        /// <param name="applicationExceptionMessage"></param>
        /// <param name="causeOfError"></param>
        private void HandleException(string applicationExceptionMessage, Exception causeOfError)
        {
            var errorId = m_logger.LogUnhandledException(causeOfError);
            const string errorMessageBody = "{0} If the problem persists please contact system support. Error Reference: {1}.";
            throw new ApplicationException(string.Format(errorMessageBody, applicationExceptionMessage, errorId));
        }

        /// <summary>
        /// Ensures the values for starting a collaboration are valid
        /// </summary>
        /// <param name="endDate">End date of collaboration to be validated</param>
        /// <param name="revision">Revision to be validated</param>
        /// <param name="collaborators">Collaborators to be validated</param>
        private static void ValidateStartCollaborationParameters(DateTime endDate, Revision revision, IEnumerable<Collaborator> collaborators)
        {
            if (endDate.Date < DateTime.UtcNow.Date)
                throw new ArgumentException("Collaboration cannot be set to end before today", "endDate");
            if (revision == null)
                throw new ArgumentNullException("revision");
            if (revision.Status != RevisionStatus.Draft)
                throw new ArgumentException("Revision must be in draft to start collaboration", "revision");
            if (collaborators == null)
                throw new ArgumentNullException("collaborators");
            if (!collaborators.Any())
                throw new ArgumentException("Cannot start collaboration without collaborators", "collaborators");

            var numberOfDuplicatedCollaborators = collaborators.GroupBy(collaborator => collaborator.User.Id)
                .Count(x => x.Count() > 1);

            if (numberOfDuplicatedCollaborators > 0)
                throw new ArgumentException("The list of collaborators contains duplicates", "collaborators");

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
        public int RaiseCommentSheet(ChangeProposal changeProposal, User raisingUser, Classification classification, Releasability releasability, ClientContext sharePointContext)
        {
            var commentSheetType = GetRepository<CapabilityTeamDocumentType>().GetCommentSheetType();

            return GenerateNewCommentSheet(commentSheetType, changeProposal,
                raisingUser, classification, releasability,
                sharePointContext, SharePointContentTypes.COMMENT_SHEET);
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
        /// <param name="contentType">The SharePoint content type for a comment sheet.</param>
        /// <returns>ID of the comment sheet the comment sheet revision belongs to.</returns>
        private int GenerateNewCommentSheet(CapabilityTeamDocumentType commentSheetType, ChangeProposal changeProposal,
            User raisingUser, Classification classification, Releasability releasability,
            ClientContext sharePointContext, SharePointContentTypes contentType)
        {
            var commentSheetRevision = changeProposal.RaiseCommentSheet(
                raisingUser.GetParticipatingEntity(), changeProposal.SubmittedTo().CurrentMeeting, classification, releasability, commentSheetType);

            GetRepository<ChangeProposal>().Save(changeProposal);
            var commentSheet = commentSheetRevision.Document;

            var docxFileType = GetRepository<FileType>().GetDocx();

            var file = new Models.Domain.File(commentSheetRevision.DocumentNumberForRevision, docxFileType, raisingUser);
            commentSheetRevision.AttachFile(file);

            var documentCreator = new BaseDocumentCreator(sharePointContext, contentType, commentSheet);

            GetRepository<ChangeProposal>().Save(changeProposal);

            var sharePointDraftCreator = new SharePointDraftCreator(sharePointContext);
            sharePointDraftCreator.SaveDraft(commentSheetRevision, documentCreator.GenerateDocumentStream(), docxFileType);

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
        public int RaiseMultiLinkCommentSheet(ChangeProposalGroupBase multiGroupBase, User raisingUser,
            Classification classification, Releasability releasability, ClientContext sharePointContext)
        {
            var commentSheetType = GetRepository<CapabilityTeamDocumentType>().GetCommentSheetType();

            return GenerateNewMultiLinkCommentSheet(commentSheetType, multiGroupBase,
                raisingUser, classification, releasability,
                sharePointContext, SharePointContentTypes.COMMENT_SHEET);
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
        /// <param name="contentType">The SharePoint content type for a comment sheet.</param>
        /// <returns>ID of the comment sheet the comment sheet revision belongs to.</returns>
        private int GenerateNewMultiLinkCommentSheet(CapabilityTeamDocumentType commentSheetType, ChangeProposalGroupBase multiGroupBase,
            User raisingUser, Classification classification, Releasability releasability,
            ClientContext sharePointContext, SharePointContentTypes contentType)
        {
            var commentSheetRevision = multiGroupBase.RaiseCommentSheet(
                raisingUser.GetParticipatingEntity(), multiGroupBase.Group.CurrentMeeting, classification, releasability, commentSheetType);

            GetRepository<ChangeProposalGroupBase>().Save(multiGroupBase);
            var commentSheet = commentSheetRevision.Document;

            var docxFileType = GetRepository<FileType>().GetDocx();

            var file = new Models.Domain.File(commentSheetRevision.DocumentNumberForRevision, docxFileType, raisingUser);
            commentSheetRevision.AttachFile(file);

            var documentCreator = new BaseDocumentCreator(sharePointContext, contentType, commentSheet);

            GetRepository<ChangeProposalGroupBase>().Save(multiGroupBase);

            var sharePointDraftCreator = new SharePointDraftCreator(sharePointContext);
            sharePointDraftCreator.SaveDraft(commentSheetRevision, documentCreator.GenerateDocumentStream(), docxFileType);

            return commentSheet.Id;
        }
    }
}
