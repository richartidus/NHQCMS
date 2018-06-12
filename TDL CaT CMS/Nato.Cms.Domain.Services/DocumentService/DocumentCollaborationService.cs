using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using Nato.Cms.Common;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.DocumentService.Models.Collaborations;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Logging;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Service for the interaction with <see cref="DocumentCollaboration"/> entities.
    /// </summary>
    public class DocumentCollaborationService : BaseDbEntityService<DocumentCollaboration>, IDocumentCollaborationService
    {
        /// <summary>
        /// Mail sender used to mail collaboration participants.
        /// </summary>
        private readonly ICollaborationMailSender _collaborationMailSender;

        /// <summary>
        /// Used for logging messages.
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// Service for interacting with <see cref="Account"/> entities.
        /// </summary>
        private readonly IAccountService _accountService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentCollaborationService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="mailSender">Mail sender used to mail collaboration participants.</param>
        /// <param name="logger">Logger for logging messages that occur within the class.</param>
        /// <param name="accountService">Service for interacting with <see cref="Account"/> entities.</param>
        public DocumentCollaborationService(
            UnitOfWork unitOfWork,
            ICollaborationMailSender mailSender,
            ILogger logger,
            IAccountService accountService)
            : base(unitOfWork)
        {
            _collaborationMailSender = mailSender
                ?? throw new ArgumentNullException(nameof(mailSender), "Cannot be null.");
            _logger = logger
                ?? throw new ArgumentNullException(nameof(logger), "Cannot be null.");
            _accountService = accountService
                ?? throw new ArgumentNullException(nameof(Account), "Cannot be null.");
        }

        /// <summary>
        /// Acknowledge a <see cref="DocumentCollaboration"/>, allowing it to expire.
        /// </summary>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> that is due to expire.</param>
        /// <param name="currentUser">The <see cref="User"/> that is performing the action.</param>
        public void AcknowledgeCollaboration(DocumentCollaboration collaboration, User currentUser)
        {
            ValidateAcknowledgeCollaborationParameters(collaboration, currentUser);

            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    collaboration.AllowToExpire = true;
                    collaboration.AwaitingOriginatorAcknowledgement = false;

                    // Add history of collaboration being set to expire.
                    collaboration.CollaborationMessages.Add(new CollaborationMessage
                    {
                        Author = currentUser,
                        Message = $"Collaboration permitted to expire. Collaboration will now expire on {collaboration.TargetEndDate.ToLongDateString()}.",
                        TimeSubmitted = DateTime.UtcNow
                    });

                    Save(collaboration);
                    _collaborationMailSender
                        .SetDocumentCollaboration(collaboration)
                        .SetReason(CollaborationChangeReason.CollaborationAcknowledgedToExpire)
                        .NotifyCollaborators(currentUser);

                    transaction.Commit();
                }
                catch (Exception exception)
                {
                    transaction.Rollback();
                    HandleException(
                        string.Format("An error occurred while acknowledging expiration of collaboration {0}.", collaboration.Id),
                        exception);
                }
            }
        }

        /// <summary>
        /// Starts a phase of a collaboration on a document revision.
        /// </summary>
        /// <param name="collaborationDetails">The details of the collaboration.</param>
        /// <param name="currentUser">The current user performing the action.</param>
        /// <returns>Created collaboration document.</returns>
        public DocumentCollaboration StartCollaboration(NewCollaborationDetails collaborationDetails, User currentUser)
        {
            // Check details are valid.
            if (collaborationDetails == null)
            {
                throw new ArgumentNullException(nameof(collaborationDetails), $"{nameof(collaborationDetails)} cannot be null.");
            }

            ValidateStartCollaborationParameters(collaborationDetails);

            // Create collaboration.
            var collaboration = CreateCollaboration(collaborationDetails);
            InitiateCollaboration(collaboration, collaborationDetails.Message, currentUser);

            // Send message to collaborators.
            AddMessageToCollaboration(collaboration, collaborationDetails.Message, collaborationDetails.User);
            NotifyHeadOfDelegatesNewCollaboration(collaboration);
            return collaboration;
        }

        /// <summary>
        /// Ends the collaboration in the CMS.
        /// </summary>
        /// <param name="documentCollaboration">List of collaborations to update in the database.</param>
        /// <param name="reason">Reason that the collaboration has ended.</param>
        /// <param name="currentUser">The current user performing the action.</param>
        public void EndCollaboration(DocumentCollaboration documentCollaboration, CollaborationChangeReason reason, User currentUser = null)
        {
            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    documentCollaboration.Revision.SetToDraft();
                    documentCollaboration.EndDate = DateTime.UtcNow;

                    // Add history of collaboration ending.
                    documentCollaboration.CollaborationMessages.Add(new CollaborationMessage
                    {
                        Author = currentUser ?? documentCollaboration.OriginatorUser,
                        Message = currentUser != null ? "Collaboration ended - Ended by user." : "Collaboration ended - Time Expired.",
                        TimeSubmitted = DateTime.UtcNow
                    });

                    Save(documentCollaboration);
                    transaction.Commit();
                    _collaborationMailSender
                        .SetDocumentCollaboration(documentCollaboration)
                        .SetReason(reason)
                        .NotifyCollaborators(currentUser);

                    transaction.Commit();
                }
                catch (SmtpException exception)
                {
                    HandleException(
                        "An error occurred whilst sending mail. Collaboration has been successfully ended.",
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
        /// <param name="currentUser">The current user performing the action.</param>
        public void NotifyIntentionToStopCollaboration(
            DocumentCollaboration documentCollaboration,
            CollaborationChangeReason reason,
            User currentUser)
        {
            _collaborationMailSender
                .SetDocumentCollaboration(documentCollaboration)
                .SetReason(reason)
                .NotifyCollaborators(currentUser);
        }

        /// <summary>
        /// Extend the date for all <see cref="DocumentCollaboration"/> entities that have exceeded the
        /// <see cref="DocumentCollaboration.TargetEndDate"/>.
        /// </summary>
        public void ExtendElapsedCollaborations()
        {
            var unclosedCollaborations = GetAll()
                .Where(collaboration => collaboration.EndDate == null)
                .ToList();

            var collaborationsToNotify = unclosedCollaborations.Where(collaboration => collaboration.IsDueToExpire && collaboration.AllowToExpire == false);
            var collaborationsToClose = unclosedCollaborations.Where(collaboration => collaboration.IsExpired && collaboration.AllowToExpire == true);
            var collaborationsToExtend = unclosedCollaborations.Where(collaboration => collaboration.IsExpired && collaboration.AllowToExpire == false);

            // Notify Originator that collaborations are due to expire, and have not informed the originator already.
            collaborationsToNotify
                .Where(collaboration => collaboration.AwaitingOriginatorAcknowledgement == false)
                .ToList()
                .ForEach(collaboration => NotifyOriginatorOfAcknowledgementRequirement(collaboration));

            // Extend Collaborations that have expired, but not permitted to expire.
            collaborationsToExtend
                .ToList()
                .ForEach(collaboration => ExtendCollaboration(collaboration));

            // End Collaborations that have expired, and been permitted to expire.
            collaborationsToClose
                .ToList()
                .ForEach(collaboration => EndCollaboration(collaboration, CollaborationChangeReason.CollaborationExpired));
        }

        /// <summary>
        /// Extends a collaboration to a new target end date.
        /// </summary>
        /// <param name="documentCollaboration">The collaboration to extend.</param>
        /// <param name="newTargetEndDate">New target end date for the collaboration.</param>
        /// <param name="currentUser">The user to send out collaborator notifications with.</param>
        public void ExtendCollaboration(DocumentCollaboration documentCollaboration, DateTime newTargetEndDate, User currentUser)
        {
            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    // Ensure details are valid to extend collaboration.
                    ValidateExtendCollaboration(documentCollaboration, newTargetEndDate);

                    // Set the new target end date.
                    // Collaborations end at end of the day, so ensure the time of the end date is the end of the day.
                    documentCollaboration.TargetEndDate = newTargetEndDate.ToEndOfDay();

                    // Mark the collaboration as no longer needing to be responded to.
                    documentCollaboration.AwaitingOriginatorAcknowledgement = false;

                    // Add history of collaboration being extended.
                    documentCollaboration.CollaborationMessages.Add(new CollaborationMessage
                    {
                        Author = currentUser,
                        Message =
                            $"Collaboration end date on document collaboration {documentCollaboration.Revision.DocumentNumber} has been extended. " +
                            $"It is now due to expire on {documentCollaboration.TargetEndDate.ToLongDateString()}",
                        TimeSubmitted = DateTime.UtcNow
                    });

                    // Save the changes to the database and notify users of the change.
                    Save(documentCollaboration);
                    _collaborationMailSender
                        .SetDocumentCollaboration(documentCollaboration)
                        .SetReason(CollaborationChangeReason.CollaborationExtended)
                        .NotifyCollaborators(currentUser);

                    // Everything has been successful, commit the changes to the database.
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Add a message to a collaboration.
        /// </summary>
        /// <param name="collaboration">The collaboration to add the message to.</param>
        /// <param name="message">Message to add to the collaboration.</param>
        /// <param name="user">The user who created the message.</param>
        public void AddMessageToCollaboration(DocumentCollaboration collaboration, string message, User user)
        {
            ValidateCollaboration(collaboration);
            ValidateUser(user);
            if (!string.IsNullOrWhiteSpace(message))
            {
                var collaborationMessage = new CollaborationMessage
                {
                    Author = user,
                    Collaboration = collaboration,
                    Message = message,
                    TimeSubmitted = DateTime.UtcNow
                };

                SaveCollaborationMessage(collaborationMessage, user);
            }
        }

        /// <summary>
        /// Add a list of <see cref="Collaborator"/> entities to a <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="collaborators">The <see cref="Collaborator"/> entities to add to the <see cref="DocumentCollaboration"/>.</param>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> to add to the <see cref="Collaborator"/>.</param>
        public void AddCollaborators(
            IEnumerable<Collaborator> collaborators,
            DocumentCollaboration collaboration)
        {
            // Validate that the parameters are in a valid state.
            ValidateAddCollaboratorsParameters(collaborators, collaboration);

            collaboration.Collaborators.AddRange(collaborators.Distinct());

            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    Save(collaboration);

                    transaction.Commit();

                    _collaborationMailSender
                        .SetDocumentCollaboration(collaboration)
                        .SetReason(CollaborationChangeReason.NewCollaborators)
                        .SetNewCollaborators(collaborators.Distinct())
                        .NotifyCollaborators(null);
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

            var collaboratorUsers = collaborators
                .Select(c => c.User)
                .ToList();

            NotifyHeadOfDelegatesNewCollaborators(collaboration, collaboratorUsers);
        }

        /// <summary>
        /// Returns a boolean value as to whether the provided <see cref="User"/> is the originator
        /// of the provided <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="documentCollaboration">The <see cref="DocumentCollaboration"/> for originator check.</param>
        /// <param name="currentUser">The current <see cref="User"/> for the originator check.</param>
        /// <returns>A boolean value as to whether the provided <see cref="User"/> is the originator.</returns>
        public bool IsOriginator(DocumentCollaboration documentCollaboration, User currentUser)
        {
            // Ensure both arguments are not null.
            ValidateCollaboration(documentCollaboration);
            ValidateUser(currentUser);

            return documentCollaboration.OriginatorUser.Id == currentUser.Id;
        }

        /// <summary>
        /// Creates a Query that collects Collaborators for user as Collaborator.
        /// </summary>
        /// <param name="user">The User to get the collaborations for.</param>
        /// <returns>Collaborations for a user as Collaborator.</returns>
        public IQueryable<DocumentCollaboration> GetActiveForUserAsCollaborator(User user)
        {
            return GetAll()
                .Where(documentCollaboration =>
                    documentCollaboration.EndDate == null &&
                    documentCollaboration.Collaborators.Any(collaborator => collaborator.User.Id == user.Id));
        }

        /// <summary>
        /// Creates a Query that collects Collaborators for user as Collaborator.
        /// </summary>
        /// <param name="user">The User to get the collaborations for.</param>
        /// <param name="group">The Group to get the collaborations for.</param>
        /// <returns>Collaborations for a user in a group as Collaborator.</returns>
        public IQueryable<DocumentCollaboration> GetActiveForUserAsCollaboratorGroup(User user, Group group)
        {
            return GetActiveForUserAsCollaborator(user)
                    .Where(documentCollaboration => documentCollaboration.Revision.Document.Group.Id == group.Id);
        }

        /// <summary>
        /// Creates a Query that collects Collaborators for user as Originator.
        /// </summary>
        /// <param name="user">The User to get the collaborations for.</param>
        /// <returns>Collaborations for a user as Originator.</returns>
        public IQueryable<DocumentCollaboration> GetActiveForUserAsOriginator(User user)
        {
            return GetAll()
                .Where(documentCollaboration =>
                    documentCollaboration.EndDate == null &&
                    documentCollaboration.OriginatorUser.Id == user.Id);
        }

        /// <summary>
        /// Creates a Query that collects Collaborators for user as Originator.
        /// </summary>
        /// <param name="user">The User to get the collaborations for.</param>
        /// <param name="group">The Group to get the collaborations for.</param>
        /// <returns>Collaborations for a user in a group as Originator.</returns>
        public IQueryable<DocumentCollaboration> GetActiveForUserAsOriginatorGroup(User user, Group group)
        {
            return GetActiveForUserAsOriginator(user)
                .Where(documentCollaboration => documentCollaboration.Revision.Document.Group.Id == group.Id);
        }

        /// <summary>
        /// Validate an entity.
        /// </summary>
        /// <param name="collaboration">Entity to validate.</param>
        /// <param name="modelErrors">Model errors.</param>
        protected override void Validate(DocumentCollaboration collaboration, Dictionary<string, string> modelErrors)
        {
            if (collaboration.TargetEndDate.Date < collaboration.StartDate.Date)
            {
                modelErrors.Add(nameof(collaboration.TargetEndDate), "Target End Date cannot be before the start date.");
            }
        }

        /// <summary>
        /// Send a message to a collaborator that the originator has added a collaborator.
        /// </summary>
        /// <param name="collaboration">The collaboration in context of the notification.</param>
        private void NotifyHeadOfDelegatesNewCollaboration(DocumentCollaboration collaboration)
        {
            var groupsToNotify = collaboration
                .Collaborators
                .Select(c => c.User)
                .SelectMany(u => u.Accounts)
                .Select(g => g.GroupId);

            groupsToNotify = groupsToNotify.Distinct().ToList();

            var hodUsersToNotify = new List<User>();
            var hodAccounts = _accountService.GetAll()
                    .Where(a => a.Role == AccountRole.HeadOfDelegation)
                    .ToList();

            foreach (var group in groupsToNotify)
            {
                hodUsersToNotify.AddRange(hodAccounts
                    .Where(g => g.GroupId == group)
                    .Select(g => g.User)
                    .ToList());
            }

            var headOfdelegates = hodUsersToNotify.Distinct().ToList();
            _collaborationMailSender
                .SetDocumentCollaboration(collaboration)
                .SetReason(CollaborationChangeReason.NewCollaborators)
                .NotifyHeadOfDelegates(headOfdelegates);
        }

        /// <summary>
        /// Send a message to a collaborator that the originator has added a collaborator.
        /// </summary>
        /// <param name="collaboration">The collaboration in context of the notification.</param>
        /// <param name="users">The new collaborators.</param>
        private void NotifyHeadOfDelegatesNewCollaborators(
            DocumentCollaboration collaboration,
            List<User> users)
        {
            var groupsToNotify = users
                .SelectMany(u => u.Accounts)
                .Select(g => g.GroupId);

            groupsToNotify = groupsToNotify.Distinct().ToList();

            var hodUsersToNotify = new List<User>();
            var hodAccounts = _accountService.GetAll()
                    .Where(a => a.Role == AccountRole.HeadOfDelegation)
                    .ToList();

            foreach (var group in groupsToNotify)
            {
                hodUsersToNotify.AddRange(hodAccounts
                    .Where(g => g.GroupId == group)
                    .Select(g => g.User)
                    .ToList());
            }

            var headOfdelegates = hodUsersToNotify.Distinct().ToList();
            _collaborationMailSender
                .SetDocumentCollaboration(collaboration)
                .SetReason(CollaborationChangeReason.NewCollaborators)
                .NotifyHeadOfDelegates(headOfdelegates);
        }

        /// <summary>
        /// Notify the <see cref="DocumentCollaboration.OriginatorUser"/> of a <see cref="DocumentCollaboration"/>
        /// requirement an acknowledgement of expiration.
        /// </summary>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/></param>
        private void NotifyOriginatorOfAcknowledgementRequirement(DocumentCollaboration collaboration)
        {
            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    // Do not allow the collaboration to expire..
                    collaboration.AllowToExpire = false;
                    collaboration.AwaitingOriginatorAcknowledgement = true;

                    // Add history of collaboration requiring acknowledgement.
                    collaboration.CollaborationMessages.Add(new CollaborationMessage
                    {
                        Author = collaboration.OriginatorUser,
                        Message = $"Collaboration on document collaboration {collaboration.Revision.DocumentName} is due to expire. " +
                            $"The originator must acknowledge or extend it. It is due to expire on {collaboration.TargetEndDate.ToLongDateString()}.",
                        TimeSubmitted = DateTime.UtcNow
                    });

                    Save(collaboration);
                    transaction.Commit();
                    _collaborationMailSender
                        .SetDocumentCollaboration(collaboration)
                        .SetReason(CollaborationChangeReason.CollaborationDueToExpire)
                        .NotifyOriginator();
                }
                catch (SmtpException exception)
                {
                    HandleException(
                        "An error occurred whilst sending mail. Collaboration has been successfully extended.",
                        exception);
                }
                catch (Exception exception)
                {
                    transaction.Rollback();
                    HandleException($"An error occurred while extending collaboration {collaboration.Id}.", exception);
                }
            }
        }

        /// <summary>
        /// Extend the <see cref="DocumentCollaboration"/> by a day. Notify the <see cref="DocumentCollaboration.OriginatorUser"/>
        /// that it has been extended.
        /// </summary>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> to extend.</param>
        private void ExtendCollaboration(DocumentCollaboration collaboration)
        {
            const int NumberOfCollaborationExtensionDays = 1;
            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    // Extend the collaboration.
                    collaboration.TargetEndDate = collaboration.TargetEndDate
                        .AddDays(NumberOfCollaborationExtensionDays);

                    // Add history of collaboration being extended.
                    collaboration.CollaborationMessages.Add(new CollaborationMessage
                    {
                        Author = collaboration.OriginatorUser,
                        Message = $"Collaboration end date extended to " +
                            $"{collaboration.TargetEndDate.ToLongDateString()}  - Extended by System.",
                        TimeSubmitted = DateTime.UtcNow
                    });

                    Save(collaboration);
                    transaction.Commit();
                    _collaborationMailSender
                        .SetDocumentCollaboration(collaboration)
                        .SetReason(CollaborationChangeReason.CollaborationExtended)
                        .NotifyOriginator();
                }
                catch (SmtpException exception)
                {
                    HandleException(
                        "An error occurred whilst sending mail. Collaboration has been successfully extended.",
                        exception);
                }
                catch (Exception exception)
                {
                    transaction.Rollback();
                    HandleException($"An error occurred while extending collaboration {collaboration.Id}.", exception);
                }
            }
        }

        /// <summary>
        /// Ensures that details are valid when calling <see cref="ExtendCollaboration"/>.
        /// </summary>
        /// <param name="documentCollaboration">Collaboration being extended.</param>
        /// <param name="newTargetEndDate">New target end date.</param>
        private void ValidateExtendCollaboration(DocumentCollaboration documentCollaboration, DateTime newTargetEndDate)
        {
            // Ensure new end date is in the future.
            if (newTargetEndDate <= DateTime.Now.Date)
            {
                throw new ModelInvalidException(
                    nameof(newTargetEndDate),
                    "Date must be in the future.");
            }

            // Ensure we are extending a collaboration (that the new date is after the current date).
            if (newTargetEndDate <= documentCollaboration.TargetEndDate)
            {
                throw new ModelInvalidException(
                    nameof(newTargetEndDate),
                    $"New target end date must be after the current target end date ({documentCollaboration.TargetEndDate.Date:d}).");
            }
        }

        /// <summary>
        /// Save the collaboration message and notify the users of the collaboration.
        /// </summary>
        /// <param name="message">Collaboration Message to save and notify users for.</param>
        /// <param name="user">The user who created the message.</param>
        private void SaveCollaborationMessage(CollaborationMessage message, User user)
        {
            // Add message to collaboration.
            var collaborationMessageRepo = UnitOfWork.GetRepository<CollaborationMessage>();
            collaborationMessageRepo.Save(message);

            // Send notification.
            _collaborationMailSender.NotifyNewMessage(message, user);
        }

        /// <summary>
        /// Ensures the values for starting a <see cref="DocumentCollaboration"/> are valid.
        /// </summary>
        /// <param name="details">The details of the <see cref="DocumentCollaboration"/>.</param>
        private void ValidateStartCollaborationParameters(NewCollaborationDetails details)
        {
            if (details.EndDate.Date < DateTime.UtcNow.Date)
            {
                throw new ArgumentException("Collaboration cannot be set to end before today", nameof(details.EndDate));
            }

            if (details.Revision == null)
            {
                throw new ArgumentNullException(nameof(details.Revision));
            }

            if (details.Revision.Status != RevisionStatus.Draft)
            {
                throw new ArgumentException("Revision must be in draft to start collaboration", nameof(details.Revision));
            }

            if (details.User == null)
            {
                throw new ArgumentNullException(nameof(details.User));
            }

            if (details.Collaborators == null)
            {
                throw new ArgumentNullException(nameof(details.Collaborators));
            }

            if (!details.Collaborators.Any())
            {
                throw new ArgumentException("Cannot start collaboration without collaborators", nameof(details.Collaborators));
            }

            var numberOfDuplicatedCollaborators = details.Collaborators.GroupBy(collaborator => collaborator.User.Id)
                .Count(x => x.Count() > 1);

            if (numberOfDuplicatedCollaborators > 0)
            {
                throw new ArgumentException("The list of collaborators contains duplicates", nameof(details.Collaborators));
            }
        }

        /// <summary>
        /// Validate that the provided <see cref="Collaborator"/> and <see cref="DocumentCollaboration"/> entities
        /// are valid, before adding the <see cref="Collaborator"/> entities to the <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="collaborators">The <see cref="Collaborator"/> for the <see cref="DocumentCollaboration"/>.</param>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> to add <see cref="Collaborator"/> entities to.</param>
        private void ValidateAddCollaboratorsParameters(IEnumerable<Collaborator> collaborators, DocumentCollaboration collaboration)
        {
            var modelErrors = new Dictionary<string, string>();
            ValidateCollaboration(collaboration);

            if (collaborators == null)
            {
                throw new ArgumentNullException(nameof(collaborators), "Collaborators cannot be null.");
            }

            if (collaboration.IsClosed)
            {
                modelErrors.Add(nameof(collaboration.Status), "Collaboration is not open.");
            }

            var uniqueNewCollaborators = collaborators
               .Where(collaborator => collaboration.Collaborators.Any(c => collaborator.User.Id == c.User.Id) == false)
               .Distinct();

            if (uniqueNewCollaborators.Any() == false)
            {
                modelErrors.Add(nameof(collaborators), "No new collaborators provided.");
            }

            if (modelErrors.Any())
            {
                throw new ModelInvalidException(modelErrors);
            }
        }

        /// <summary>
        /// Validate the parameters for a <see cref="AcknowledgeCollaboration(DocumentCollaboration, User)"/> operation.
        /// </summary>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> to be validated.</param>
        /// <param name="user">The current <see cref="User"/> to be validated.</param>
        private void ValidateAcknowledgeCollaborationParameters(DocumentCollaboration collaboration, User user)
        {
            var modelErrors = new Dictionary<string, string>();
            ValidateCollaboration(collaboration);
            ValidateUser(user);

            if (collaboration.AwaitingOriginatorAcknowledgement == false)
            {
                modelErrors.Add(nameof(collaboration.Status), "Collaboration is not awaiting originator acknowledgement.");
            }

            if (IsOriginator(collaboration, user) == false)
            {
                modelErrors.Add(nameof(user), "User is not an originator of the collaboration.");
            }

            if (modelErrors.Any())
            {
                throw new ModelInvalidException(modelErrors);
            }
        }

        /// <summary>
        /// Factory method that creates the collaboration.
        /// </summary>
        /// <param name="collaborationDetails">The details of the <see cref="DocumentCollaboration"/>.</param>
        /// <returns>New collaboration, constructed from the objects provided.</returns>
        private DocumentCollaboration CreateCollaboration(NewCollaborationDetails collaborationDetails)
        {
            var collaboration = new DocumentCollaboration(collaborationDetails.EndDate, collaborationDetails.Revision, collaborationDetails.User);
            collaboration.Revision.SetToUnderCollaboration();

            foreach (var collaborator in collaborationDetails.Collaborators)
            {
                collaboration.Collaborators.Add(collaborator);
            }

            return collaboration;
        }

        /// <summary>
        /// Helper function to handle exceptions thrown during system actions.
        /// Logs the error in the database and returns and application exception message to be shown to the user.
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
        /// Initiates the collaboration in the CMS.
        /// </summary>
        /// <param name="collaboration">Collaboration to be initiated.</param>
        /// <param name="message">The optional message to send to the Collaborators.</param>
        /// <param name="currentUser">The current user performing the action.</param>
        private void InitiateCollaboration(DocumentCollaboration collaboration, string message, User currentUser)
        {
            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    Save(collaboration);
                    _collaborationMailSender
                        .SetDocumentCollaboration(collaboration)
                        .SetReason(CollaborationChangeReason.NewCollaboration)
                        .SetCustomMessage(message)
                        .NotifyCollaborators(currentUser);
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
        /// Validate that a <see cref="User"/> object is in a state that can be used by the service.
        /// </summary>
        /// <param name="user">User object to validate.</param>
        private void ValidateUser(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be null.");
            }
        }
    }
}
