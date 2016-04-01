using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Domain.Services
{
    /// <summary>
    /// Helpers for working with notifications.
    /// </summary>
    public class NotificationService : INotificationService
    {
        /// <summary>
        /// Mail handler to use when working with mail messages.
        /// </summary>
        private readonly IMailHandler m_mailHandler;

        /// <summary>
        /// Unit of Work to use for database operations.
        /// </summary>
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// Service to use for generating system URLs.
        /// </summary>
        private readonly IUrlService m_urlService;

        /// <summary>
        /// Create a service for sending notifications.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for database access.</param>
        /// <param name="mailHandler">Mail handler to use when sending emails.</param>
        /// <param name="urlService">Service for generating system URLs.</param>
        public NotificationService(UnitOfWork unitOfWork, IMailHandler mailHandler, IUrlService urlService)
        {
            m_unitOfWork = unitOfWork;
            m_mailHandler = mailHandler;
            m_urlService = urlService;
        }

        /// <summary>
        /// Creates a new notification for a single user. Also sends an email if the category is Action.
        /// </summary>
        /// <param name="user">The user the notification will appear for.</param>
        /// <param name="source">Group notification is from</param>
        /// <param name="category">The category the notification belongs to.</param>
        /// <param name="message">The content of the notification.</param>
        /// <param name="controller">The controller the notification is related to. Used in links.</param>
        /// <param name="action">The action the notification is related to. Used in links.</param>
        public void SendNotification(
            Models.Domain.User user,
            Group source,
            Notification.Categories category,
            string message,
            string controller = null,
            string action = null,
            int? actionId = null)
        {
            var notification = new Notification
            {
                Time = DateTime.Now,
                User = user,
                Message = message,
                Action = action,
                Controller = controller,
                Category = category,
                ActionId = actionId
            };

            m_unitOfWork.GetRepository<Notification>().Save(notification);
            if (IsRecieveEmailNotificationsOn(user, source))
            {
                SendNotificationEmail(notification);
            }
        }

        /// <summary>
        /// Get the object responsible for dealing with sending emails to users within the system
        /// </summary>
        /// <returns>Returns a <see cref="IMailHandler"/> for sending emails directly to a user</returns>
        public IMailHandler GetEmailHandler()
        {
            return m_mailHandler;
        }

        /// <summary>
        /// Sends notifications to relevant users about a check out on a draft revision being discarded.
        /// </summary>
        /// <param name="document">The document where the check out has been discarded.</param>
        /// <param name="userDiscardingCheckOut">The user that has discarded the check out.</param>
        public void NotifyDraftCheckOutDiscarded(Document document, Models.Domain.User userDiscardingCheckOut)
        {
            var draftRevision = document.GetUnpublishedRevision();

            var usersToNotify = GetUsersToNotifyForDraft(draftRevision);
            foreach (var userToNotify in usersToNotify)
            {
                var notificationMessage =
                    string.Format(
                        "The check out on draft document '{0}' has been discarded by {1} {2}.",
                        document.DocumentNumber,
                        userDiscardingCheckOut.FirstName,
                        userDiscardingCheckOut.LastName);

                SendNotification(
                    userToNotify,
                    document.SubmittedTo(),
                    Notification.Categories.Information,
                    notificationMessage,
                    "Documents",
                    "Document",
                    document.Id);
            }
        }

        /// <summary>
        /// Sends notifications to relevant users about a draft revision of a document being checked out.
        /// </summary>
        /// <param name="document">The document that has been checked out.</param>
        /// <param name="userCheckingOut">The user that the document has been checked out to.</param>
        public void NotifyDraftCheckedOut(Document document, Models.Domain.User userCheckingOut)
        {
            var draftRevision = document.GetUnpublishedRevision();

            var usersToNotify = GetUsersToNotifyForDraft(draftRevision);
            foreach (var userToNotify in usersToNotify)
            {
                var notificationMessage = string.Format(
                    "Draft document '{0}' has been checked out by {1} {2}.",
                    document.DocumentNumber,
                    userCheckingOut.FirstName,
                    userCheckingOut.LastName);

                SendNotification(
                    userToNotify,
                    document.SubmittedTo(),
                    Notification.Categories.Information,
                    notificationMessage,
                    "Documents",
                    "Document",
                    document.Id);
            }
        }

        /// <summary>
        /// Sends notifications to relevant users about a draft revision of a document being checked in.
        /// </summary>
        /// <param name="document">The document that has been checked in.</param>
        /// <param name="userCheckingIn">The user that the document was checked out to.</param>
        public void NotifyDraftCheckedIn(Document document, Models.Domain.User userCheckingIn)
        {
            var draftRevision = document.GetUnpublishedRevision();

            var usersToNotify = GetUsersToNotifyForDraft(draftRevision);
            foreach (var userToNotify in usersToNotify)
            {
                var notificationMessage = string.Format(
                    "Draft document '{0}' has been checked in by {1} {2}.",
                    document.DocumentNumber,
                    userCheckingIn.FirstName,
                    userCheckingIn.LastName);

                SendNotification(
                    userToNotify,
                    document.SubmittedTo(),
                    Notification.Categories.Information,
                    notificationMessage,
                    "Documents",
                    "Document",
                    document.Id);
            }
        }

        /// <summary>
        /// Sends notifications to relevant users about a draft revision of a document being requested for publishing.
        /// </summary>
        /// <param name="document">The document containing the draft that the user is requesting to publish.</param>
        /// <param name="userRequestingPublish">The user that is requesting a draft be publish.</param>
        public void NotifyDraftPublishRequest(Document document, Models.Domain.User userRequestingPublish)
        {
            var draftRevision = document.GetUnpublishedRevision();

            var usersToNotify = GetUsersToNotifyForDraftPublishRequest(draftRevision);

            foreach (var userToNotify in usersToNotify)
            {
                var notificationMessage =
                    string.Format(
                        "{1} {2} has requested that draft document '{0}' should be published.",
                        document.DocumentNumber,
                        userRequestingPublish.FirstName,
                        userRequestingPublish.LastName);

                SendNotification(
                    userToNotify,
                    document.SubmittedTo(),
                    Notification.Categories.Information,
                    notificationMessage,
                    "Documents",
                    "Document",
                    document.Id);
            }
        }

        /// <summary>
        /// Sends notifications to relevant users about a draft revision of a document being published to a group.
        /// </summary>
        /// <param name="document">The document containing the draft that the user is requesting to publish.</param>
        public void NotifyDraftPublish(Document document)
        {
            var latestRevision = document.GetLatestRevision();

            var usersToNotify = GetUsersInGroup(latestRevision);

            foreach (var userToNotify in usersToNotify)
            {
                var notificationMessage = string.Format(
                    "{0} has published '{1}' to the {2} group.",
                    document.Originator.Name,
                    document.DocumentNumber,
                    latestRevision.Meeting.Group.Name);

                SendNotification(
                    userToNotify,
                    document.SubmittedTo(),
                    Notification.Categories.Information,
                    notificationMessage,
                    "Documents",
                    "Document",
                    document.Id);
            }
        }

        /// <summary>
        /// Sends notifications to relevant users about a draft revision of a document being rejected for publishing.
        /// </summary>
        /// <param name="document">The document containing the draft that the user is rejecting.</param>
        /// <param name="userRejectingDraft">The user that is rejecting the draft.</param>
        public void NotifyDraftRejection(Document document, Models.Domain.User userRejectingDraft, string reason)
        {
            var draftRevision = document.GetUnpublishedRevision();

            var usersToNotify = GetUsersToNotifyForDraft(draftRevision);

            foreach (var userToNotify in usersToNotify)
            {
                var notificationMessage =
                    string.Format(
                        "{1} {2} has rejected the request to publish the draft document '{0}'. The reason was:" +
                        Environment.NewLine + "{3}",
                        document.DocumentNumber,
                        userRejectingDraft.FirstName,
                        userRejectingDraft.LastName,
                        reason);

                SendNotification(
                    userToNotify,
                    document.SubmittedTo(),
                    Notification.Categories.Information,
                    notificationMessage,
                    "Documents",
                    "Document",
                    document.Id);
            }
        }

        /// <summary>
        /// Gets an enumerable of users that need to be notified about changes to the passed draft.
        /// </summary>
        /// <param name="draftRevision">The draft revision to notify users about.</param>
        /// <returns>IEnumerable of users to notify.</returns>
        private IEnumerable<Models.Domain.User> GetUsersToNotifyForDraftPublishRequest(Revision draftRevision)
        {
            var hodsInGroup = GetHoDsInGroupOfRevision(draftRevision);

            // Filter list down to only users with the same entity as the document's owner.
            var draftHoDs = hodsInGroup.Where(
                user =>
                    user.GetParticipatingEntity().Id == draftRevision.Document.Originator.Id).ToList();

            return draftHoDs;
        }

        /// <summary>
        /// Gets an enumerable of users that need to be notified about changes to the passed draft.
        /// </summary>
        /// <param name="draftRevision">The draft revision to notify users about.</param>
        /// <returns>IEnumerable of users to notify.</returns>
        private IEnumerable<Models.Domain.User> GetUsersToNotifyForDraft(Revision draftRevision)
        {
            var notificationUsers = default(IEnumerable<Models.Domain.User>);

            if (draftRevision.Document is CapabilityTeamDocument)
            {
                notificationUsers = GetUsersToNotifyForCapabilityTeamDraft(draftRevision);
            }
            else if (draftRevision.Document is ImsDocument)
            {
                notificationUsers = GetUsersToNotifyForImsDraft(draftRevision);
            }
            else
            {
                throw new NotImplementedException(
                    string.Format(
                        "Document type {0} does not have notifications implemented.",
                        draftRevision.Document.GetType()));
            }

            return notificationUsers;
        }

        /// <summary>
        /// Gets an enumerable of users that need to be notified about changes to an IMS draft.
        /// </summary>
        /// <param name="draftRevision">The draft revision to notify users about.</param>
        /// <returns>IEnumerable of users to notify.</returns>
        private IEnumerable<Models.Domain.User> GetUsersToNotifyForImsDraft(Revision draftRevision)
        {
            // Filter list down to only users with the same entity as the document's owner.
            var draftUsers = GetDraftCollaborators(draftRevision);

            return draftUsers;
        }

        /// <summary>
        /// Gets an enumerable of users that need to be notified about changes to a Capability Team draft.
        /// </summary>
        /// <param name="draftRevision">The draft revision to notify users about.</param>
        /// <returns>IEnumerable of users to notify.</returns>
        private IEnumerable<Models.Domain.User> GetUsersToNotifyForCapabilityTeamDraft(Revision draftRevision)
        {
            var usersInGroup = GetUsersInGroup(draftRevision);

            // Filter list down to only users with the same entity as the document's owner.
            var draftUsers = usersInGroup.Where(
                user =>
                    user.GetParticipatingEntity().Id == draftRevision.Document.Originator.Id).ToList();

            // Add any draft collaborators on the document.
            draftUsers.AddRange(GetDraftCollaborators(draftRevision));

            return draftUsers;
        }

        /// <summary>
        /// Gets the collaborators associated with a revision if there is an active collaboration.
        /// </summary>
        /// <param name="draftRevision">The draft revision to get collaborators of.</param>
        /// <returns>Enumerable of users that are collaborators, or empty enumerable if there is no active collaboration.</returns>
        private static IEnumerable<Models.Domain.User> GetDraftCollaborators(Revision draftRevision)
        {
            IEnumerable<Models.Domain.User> collaborators = new List<Models.Domain.User>();

            if (draftRevision.ActiveCollaboration != null)
            {
                collaborators = draftRevision.ActiveCollaboration.Collaborators.Select(
                    collaborator => collaborator.User);
            }

            return collaborators;
        }

        /// <summary>
        /// Gets head of delegations associated with a group (regardless of NATO/limited status).
        /// </summary>
        /// <param name="draftRevision">Revision to get the group HoDs for.</param>
        /// <returns>HoDs of the group of the draft revision.</returns>
        private IEnumerable<Models.Domain.User> GetHoDsInGroupOfRevision(Revision draftRevision)
        {
            var associatedGroup = draftRevision.Meeting.Group;

            // Get the users in the group with the correct roles, then ToList so we can use GetParticipatingEntity later.
            var usersInGroup = m_unitOfWork.GetRepository<Account>().Get(
                account =>
                    account.Group.Id == associatedGroup.Id
                    && account.Status == Account.AccountStatus.Activated
                    && (account.Role == Role.NatoHeadOfDelegation || account.Role == Role.LimitedHeadOfDelegation))
                .Select(account => account.User).ToList();

            return usersInGroup;
        }

        private IEnumerable<Models.Domain.User> GetUsersInGroup(Revision draftRevision)
        {
            var associatedGroup = draftRevision.Meeting.Group;

            // Get the users in the group with the correct roles, then ToList so we can use GetParticipatingEntity later.
            var usersInGroup = m_unitOfWork.GetRepository<Account>().Get(
                account =>
                    account.Group.Id == associatedGroup.Id
                    && account.Status == Account.AccountStatus.Activated)
                .Select(account => account.User).ToList();

            return usersInGroup;
        }

        /// <summary>
        /// Checks if the user wishes to receive email notifications for the specified group
        /// </summary>
        /// <param name="user">The user to check the email notifications of.</param>
        /// <param name="group">The group the notification is for.</param>
        /// <returns>True if user has email notifications enabled in the group, false otherwise.</returns>
        private bool IsRecieveEmailNotificationsOn(Models.Domain.User user, Group group)
        {
            // default to true as fail safe.  If the user isn't part of the group send email anyway
            var emailNotificationOn = true;

            var groupAccountMatches =
                m_unitOfWork.GetRepository<Account>()
                    .Get(account => account.User.Id == user.Id && account.Group.Id == group.Id);

            if (groupAccountMatches.Any())
            {
                emailNotificationOn = groupAccountMatches.First().RecieveEmailNotifications;
            }

            return emailNotificationOn;
        }

        /// <summary>
        /// Sends an email about a notification to the user the notification is for.
        /// </summary>
        /// <param name="notification">The notification to email.</param>
        private void SendNotificationEmail(Notification notification)
        {
            var email = m_mailHandler.NewMailMessageFromSystem(
                notification.User.Email,
                notification.User.AdditionalEmail);
            email.Subject = "New CMS Notification";
            email.Body = notification.Message
                         + Environment.NewLine + Environment.NewLine
                         + "Use the following link to open this notification in the CMS:  "
                         + m_urlService.GetAbsoluteUrl("Notification", "Open", new { id = notification.Id });

            m_mailHandler.SendMessage(email);
        }
    }
}
