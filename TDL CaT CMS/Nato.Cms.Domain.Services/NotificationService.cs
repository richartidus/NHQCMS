using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UrlService;

namespace Nato.Cms.Domain.Services
{
    /// <summary>
    /// Service for working with notifications.
    /// </summary>
    public class NotificationService : INotificationService
    {
        /// <summary>
        /// Mail handler to use when working with mail messages.
        /// </summary>
        private readonly IMailHandler _mailHandler;

        /// <summary>
        /// Unit of Work to use for database operations.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Service to use for generating system URLs.
        /// </summary>
        private readonly IUrlService _urlService;

        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for database access.</param>
        /// <param name="mailHandler">Mail handler to use when sending emails.</param>
        /// <param name="urlService">Service for generating system URLs.</param>
        public NotificationService(UnitOfWork unitOfWork, IMailHandler mailHandler, IUrlService urlService)
        {
            _unitOfWork = unitOfWork;
            _mailHandler = mailHandler;
            _urlService = urlService;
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
        /// <param name="actionId">ID parameter to pass to the action.</param>
        public void SendNotification(
            User user,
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

            _unitOfWork.GetRepository<Notification>().Save(notification);
            if (IsReceiveEmailNotificationsOn(user, source, category))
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
            return _mailHandler;
        }

        /// <summary>
        /// Sends notifications to relevant users about a check out on a draft revision being discarded.
        /// </summary>
        /// <param name="document">The document where the check out has been discarded.</param>
        /// <param name="userDiscardingCheckOut">The user that has discarded the check out.</param>
        public void NotifyDraftCheckOutDiscarded(Document document, User userDiscardingCheckOut)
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
                    document.Group,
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
        public void NotifyDraftCheckedOut(Document document, User userCheckingOut)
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
                    document.Group,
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
        public void NotifyDraftCheckedIn(Document document, User userCheckingIn)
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
                    document.Group,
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
        public void NotifyDraftPublishRequest(Document document, User userRequestingPublish)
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
                    document.Group,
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
            var latestRevision = document.GetLatestPublishedRevision();

            var usersToNotify = GetUsersInGroup(document.Group);

            foreach (var userToNotify in usersToNotify)
            {
                var notificationMessage = $"{document.Originator.Name} has published '{document.DocumentNumber}' to the {document.Group.Name} group.";

                SendNotification(
                    userToNotify,
                    document.Group,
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
        /// <param name="reason">Reason the draft was rejected.</param>
        public void NotifyDraftRejection(Document document, User userRejectingDraft, string reason)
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
                    document.Group,
                    Notification.Categories.Information,
                    notificationMessage,
                    "Documents",
                    "Document",
                    document.Id);
            }
        }

        /// <summary>
        /// Deletes a <see cref="Notification"/>.
        /// </summary>
        /// <param name="notification">Entity to delete.</param>
        public void Delete(Notification notification)
        {
            if (notification == null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            _unitOfWork.GetRepository<Notification>().Delete(notification.Id);
        }

        /// <summary>
        /// Deletes all notifications for a <see cref="User"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> to delete all notifications for.</param>
        public void DeleteAllForUser(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            // Iterate over users notifications (need to ToList because the original collection will be modified).
            foreach (var userNotification in user.Notifications.ToList())
            {
                Delete(userNotification);
            }
        }

        /// <summary>
        /// Marks all <see cref="Notification"/> for the passed <see cref="User"/> as read.
        /// </summary>
        /// <param name="user">User to mark notifications as read for.</param>
        public void MarkAllAsReadForUser(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            var unreadNotifications = user.Notifications.Where(notification => notification.Read == false);
            foreach (var unreadNotification in unreadNotifications)
            {
                unreadNotification.Read = true;
                _unitOfWork.GetRepository<Notification>().Save(unreadNotification);
            }
        }

        /// <summary>
        /// Gets the collaborators associated with a revision if there is an active collaboration.
        /// </summary>
        /// <param name="draftRevision">The draft revision to get collaborators of.</param>
        /// <returns>Enumerable of users that are collaborators, or empty enumerable if there is no active collaboration.</returns>
        private static IEnumerable<User> GetDraftCollaborators(Revision draftRevision)
        {
            IEnumerable<User> collaborators = new List<User>();

            if (draftRevision.ActiveCollaboration != null)
            {
                collaborators = draftRevision.ActiveCollaboration.Collaborators.Select(
                    collaborator => collaborator.User);
            }

            return collaborators;
        }

        /// <summary>
        /// Gets an enumerable of users that need to be notified about changes to the passed draft.
        /// </summary>
        /// <param name="draftRevision">The draft revision to notify users about.</param>
        /// <returns>IEnumerable of users to notify.</returns>
        private IEnumerable<User> GetUsersToNotifyForDraftPublishRequest(Revision draftRevision)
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
        private IEnumerable<User> GetUsersToNotifyForDraft(Revision draftRevision)
        {
            var notificationUsers = default(IEnumerable<User>);

            if (draftRevision.Document is CapabilityTeamDocument)
            {
                notificationUsers = GetUsersToNotifyForCapabilityTeamDraft(draftRevision);
            }
            else if (draftRevision.Document is GeneralDocument)
            {
                notificationUsers = GetUsersToNotifyForGeneralDocumentDraft(draftRevision);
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
        private IEnumerable<User> GetUsersToNotifyForImsDraft(Revision draftRevision)
        {
            // Filter list down to only users with the same entity as the document's owner.
            var draftUsers = GetDraftCollaborators(draftRevision);

            return draftUsers;
        }

        /// <summary>
        /// Gets an enumerable of users that need to be notified about changes to a <see cref="GeneralDocument"/>.
        /// </summary>
        /// <param name="revision">The revision to rerieve users for.</param>
        /// <returns>IEnumerable of users to notify.</returns>
        private IEnumerable<User> GetUsersToNotifyForGeneralDocumentDraft(Revision revision)
        {
            var document = revision.Document as GeneralDocument;
            var draftusers = GetUsersInGroup(document.Group);

            // Filter list down to only users with the same entity as the document's owner.
            var draftUsers = draftusers.Where(
                user =>
                    user.GetParticipatingEntity().Id == revision.Document.Originator.Id).ToList();

            // Add any draft collaborators on the document.
            draftUsers.AddRange(GetDraftCollaborators(revision));

            return draftUsers;
        }

        /// <summary>
        /// Gets an enumerable of users that need to be notified about changes to a Capability Team draft.
        /// </summary>
        /// <param name="draftRevision">The draft revision to notify users about.</param>
        /// <returns>IEnumerable of users to notify.</returns>
        private IEnumerable<User> GetUsersToNotifyForCapabilityTeamDraft(Revision draftRevision)
        {
            var usersInGroup = GetUsersInGroup(draftRevision.Meeting.Group);

            // Filter list down to only users with the same entity as the document's owner.
            var draftUsers = usersInGroup.Where(
                user =>
                    user.GetParticipatingEntity().Id == draftRevision.Document.Originator.Id).ToList();

            // Add any draft collaborators on the document.
            draftUsers.AddRange(GetDraftCollaborators(draftRevision));

            return draftUsers;
        }

        /// <summary>
        /// Gets head of delegations associated with a group (regardless of NATO/limited status).
        /// </summary>
        /// <param name="draftRevision">Revision to get the group HoDs for.</param>
        /// <returns>HoDs of the group of the draft revision.</returns>
        private IEnumerable<User> GetHoDsInGroupOfRevision(Revision draftRevision)
        {
            var associatedGroup = draftRevision.Meeting.Group;

            // Get the users in the group with the correct roles, then ToList so we can use GetParticipatingEntity later.
            var usersInGroup = _unitOfWork.GetRepository<Account>().Get(
                account =>
                    account.Group.Id == associatedGroup.Id
                    && account.Status == AccountStatus.Activated
                    && account.Role == AccountRole.HeadOfDelegation)
                .Select(account => account.User).ToList();

            return usersInGroup;
        }

        private IEnumerable<User> GetUsersInGroup(Group group)
        {
            // Get the users in the group with the correct roles, then ToList so we can use GetParticipatingEntity later.
            var usersInGroup = _unitOfWork.GetRepository<Account>().Get(
                account =>
                    account.Group.Id == group.Id
                    && account.Status == AccountStatus.Activated)
                .Select(account => account.User).ToList();

            return usersInGroup;
        }

        /// <summary>
        /// Checks if the user wishes to receive email notifications for the specified group
        /// </summary>
        /// <param name="user">The user to check the email notifications of.</param>
        /// <param name="group">The group the notification is for.</param>
        /// <param name="category">The category the notification belongs to.</param>
        /// <returns>True if user has email notifications enabled in the group, false otherwise.</returns>
        private bool IsReceiveEmailNotificationsOn(User user, Group group, Notification.Categories category)
        {
            // default to true as fail safe.  If the user isn't part of the group send email anyway
            var emailNotificationOn = true;

            var groupAccountMatches =
                _unitOfWork.GetRepository<Account>()
                    .Get(account => account.User.Id == user.Id && account.Group.Id == group.Id);

            if (groupAccountMatches.Any())
            {
                switch (category)
                {
                    case Notification.Categories.Action:
                        emailNotificationOn = groupAccountMatches.First().ReceiveEmailActionNotifications;
                        break;
                    case Notification.Categories.Information:
                        emailNotificationOn = groupAccountMatches.First().ReceiveEmailInformationNotifications;
                        break;
                }
            }

            return emailNotificationOn;
        }

        /// <summary>
        /// Sends an email about a notification to the user the notification is for.
        /// </summary>
        /// <param name="notification">The notification to email.</param>
        private void SendNotificationEmail(Notification notification)
        {
            var email = _mailHandler.NewMailMessageFromSystem(
                notification.User.Email,
                notification.User.AdditionalEmail);
            email.Subject = "New CMS Notification";
            email.Body = notification.Message
                         + Environment.NewLine + Environment.NewLine
                         + "Use the following link to open this notification in the CMS: "
                         + _urlService.GetAbsoluteUrl("Notification", "Open", new { id = notification.Id });

            _mailHandler.SendMessage(email);
        }
    }
}
