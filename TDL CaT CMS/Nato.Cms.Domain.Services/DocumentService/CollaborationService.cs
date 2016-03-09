using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Service for the interaction with <see cref="DocumentCollaboration"/> entities.
    /// </summary>
    public class CollaborationService
    {
        /// <summary>
        /// Unit of Work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Mail sender used to mail collaboration participants.
        /// </summary>
        private readonly CollaborationMailSender _collaborationMailSender;

        /// <summary>
        /// Used for logging messages.
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="CollaborationService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="mailSender">Mail sender used to mail collaboration participants.</param>
        /// <param name="logger">Logger for logging messages that occur within the class.</param>
        public CollaborationService(UnitOfWork unitOfWork, CollaborationMailSender mailSender, ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _collaborationMailSender = mailSender;
            _logger = logger;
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
        /// Initiates the collaboration in the CMS
        /// </summary>
        /// <param name="collaboration">Collaboration to be initiated</param>
        /// <param name="message">The optional message to send to the Collaborators.</param>
        private void InitiateCollaboration(DocumentCollaboration collaboration, string message)
        {
            var collaborationRepository = _unitOfWork.GetRepository<DocumentCollaboration>();
            using (var transaction = collaborationRepository.BeginTransaction())
            {
                try
                {
                    collaborationRepository.Save(collaboration);
                    _collaborationMailSender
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
        /// Send notification to super users if the automatic termination of collaboration fails
        /// </summary>
        public void AlertSuperUsersOfFailure()
        {
            var superUsers = _unitOfWork.GetRepository<User>().Get(u => u.SuperUser);

            foreach (var superUser in superUsers)
            {
                _collaborationMailSender
                    .NotifyOfAutomaticCollaborationEndFailure(superUser);
            }
        }

        /// <summary>
        /// Ends the collaboration in the CMS
        /// </summary>
        /// <param name="documentCollaboration">List of collaborations to update in the database</param>
        public void EndCollaboration(DocumentCollaboration documentCollaboration, CollaborationChangeReason reason)
        {
            var collaborationRepository = _unitOfWork.GetRepository<DocumentCollaboration>();
            using (var transaction = collaborationRepository.BeginTransaction())
            {
                try
                {
                    documentCollaboration.Revision.SetToDraft();
                    documentCollaboration.EndDate = DateTime.UtcNow;
                    collaborationRepository.Save(documentCollaboration);
                    transaction.Commit();
                    _collaborationMailSender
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
        /// Helper function to handle exceptions thrown during system actions.
        /// Logs the error in the database and returns and application exception message to be shown to the user
        /// </summary>
        /// <param name="applicationExceptionMessage">The message that will be contained within the <see cref="ApplicationException"/>.</param>
        /// <param name="causeOfError">Exception that is being handled.</param>
        private void HandleException(string applicationExceptionMessage, Exception causeOfError)
        {
            var errorId = _logger.LogUnhandledException(causeOfError);
            const string errorMessageBody =
                "{0} If the problem persists please contact system support. Error Reference: {1}.";
            throw new ApplicationException(string.Format(errorMessageBody, applicationExceptionMessage, errorId));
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
        /// Send a message to a collaborator that the originator wishes to end the collaboration
        /// </summary>
        public void NotifyIntensionToStopCollabotation(
            DocumentCollaboration documentCollaboration,
            CollaborationChangeReason reason,
            User userCheckedOutTo)
        {
            _collaborationMailSender
                .SetDocumentCollaboration(documentCollaboration)
                .SetReason(reason)
                .SetCheckedOutUser(userCheckedOutTo)
                .Send();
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
        /// Stop collaboration for all documents that have exceeded the <see cref="DocumentCollaboration"/> TargetEndDate
        /// </summary>
        public void EndElapsedCollaborations()
        {
            var itemUnderCollaboration = default(List<DocumentCollaboration>);

            itemUnderCollaboration = _unitOfWork.GetRepository<DocumentCollaboration>()
                .Get(dc => dc.TargetEndDate < DateTime.UtcNow && dc.EndDate == null)
                .ToList();

            foreach (var collaboration in itemUnderCollaboration)
            {
                EndCollaboration(collaboration, CollaborationChangeReason.TimeExpired);
            }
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
    }
}
