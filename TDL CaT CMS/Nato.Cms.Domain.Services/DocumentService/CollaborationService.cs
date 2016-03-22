using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;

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
        private readonly ICollaborationMailSender _collaborationMailSender;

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
        public CollaborationService(UnitOfWork unitOfWork, ICollaborationMailSender mailSender, ILogger logger)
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
            AddMessageToCollaboration(collaboration, message, user);
            return collaboration;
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
        /// <param name="reason">Reason that the collaboration has ended.</param>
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
        /// Send a message to a collaborator that the originator wishes to end the collaboration.
        /// </summary>
        /// <param name="documentCollaboration">Collaboration that is to be ended.</param>
        /// <param name="reason">The reason that the caller wishes to end the collaboration.</param>
        /// <param name="userCheckedOutTo">The user that the collaboration's document is checked out to currently.</param>
        public void NotifyIntentionToStopCollaboration(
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
        /// Add a message to a collaboration.
        /// </summary>
        /// <param name="collaboration">The collaboration to add the message to.</param>
        /// <param name="message">Message to add to the collaboration.</param>
        /// <param name="user">The user who created the message.</param>
        public void AddMessageToCollaboration(DocumentCollaboration collaboration, string message, SystemUser user)
        {
            ValidateCollaboration(collaboration);
            ValidateUser(user);
            if (!string.IsNullOrWhiteSpace(message))
            {
                var collaborationMessage = new CollaborationMessage()
                {
                    Author = user.CmsUser,
                    Collaboration = collaboration,
                    Message = message,
                    TimeSubmitted = DateTime.UtcNow
                };

                SaveCollaborationMessage(collaborationMessage);
            }
        }

        /// <summary>
        /// Save the collaboration message and notify the users of the collaboration.
        /// </summary>
        /// <param name="message">Collaboration Message to save and notify users for.</param>
        private void SaveCollaborationMessage(CollaborationMessage message)
        {
            // Originator User is added as a collaborator, as this is not stored in the Collaborators property.
            var collaborators = new List<Collaborator>(message.Collaboration.Collaborators);
            collaborators.Add(new Collaborator(message.Collaboration.OriginatorUser, CollaborationRight.ReadWrite));
            var collaborationMessageRepo = _unitOfWork.GetRepository<CollaborationMessage>();
            collaborationMessageRepo.Save(message);
            _collaborationMailSender.NotifyCollaboratorsOfNewMessage(message, collaborators);
        }

        /// <summary>
        /// Adds collaborators to the collaboration.
        /// </summary>
        /// <param name="collaborators">Collaborators to add to the collaboration process.</param>
        /// <param name="collaboration">Collaboration to add the collaboration to.</param>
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
                throw new ArgumentException("Collaboration cannot be set to end before today", nameof(endDate));
            }

            if (revision == null)
            {
                throw new ArgumentNullException(nameof(revision));
            }

            if (revision.Status != RevisionStatus.Draft)
            {
                throw new ArgumentException("Revision must be in draft to start collaboration", nameof(revision));
            }

            if (collaborators == null)
            {
                throw new ArgumentNullException(nameof(collaborators));
            }

            if (!collaborators.Any())
            {
                throw new ArgumentException("Cannot start collaboration without collaborators", nameof(collaborators));
            }

            var numberOfDuplicatedCollaborators = collaborators.GroupBy(collaborator => collaborator.User.Id)
                .Count(x => x.Count() > 1);

            if (numberOfDuplicatedCollaborators > 0)
            {
                throw new ArgumentException("The list of collaborators contains duplicates", nameof(collaborators));
            }
        }

        /// <summary>
        /// Factory method that creates the collaboration.
        /// </summary>
        /// <param name="endDate">The end date that the collaboration is set to.</param>
        /// <param name="revision">The document revision that the collaboration has been started for.</param>
        /// <param name="collaborators">The list of users that are involved in the collaboration.</param>
        /// <returns>New collaboration, constructed from the objects provided.</returns>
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
        /// Validate that a <see cref="DocumentCollaboration"/> object is in a state that can be used
        /// by the service.
        /// </summary>
        /// <param name="collaboration">Collaboration object to validate.</param>
        private void ValidateCollaboration(DocumentCollaboration collaboration)
        {
            if (collaboration == null)
            {
                throw new ArgumentNullException(nameof(collaboration), "Collaboration cannot be null.");
            }
        }

        /// <summary>
        /// Validate that a <see cref="SystemUser"/> object is in a state that can be used by the service.
        /// </summary>
        /// <param name="user">User object to validate.</param>
        private void ValidateUser(SystemUser user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be null.");
            }
        }
    }
}
