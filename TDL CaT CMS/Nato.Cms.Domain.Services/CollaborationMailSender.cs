using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using MoreLinq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.UrlService;

namespace Nato.Cms.Domain.Services
{
    /// <summary>
    /// Responsible for sending collaboration notifications.
    /// </summary>
    public class CollaborationMailSender : ICollaborationMailSender
    {
        /// <summary>
        /// The email content for when a new collaboration message has been created.
        /// </summary>
        private const string NewCollaborationMessageBody =
            @"{0} has added a new message for the collaboration on document: {1}, at {2}.";

        /// <summary>
        /// Responsible for sending notifications and emails.
        /// </summary>
        private readonly INotificationService _notificationService;

        /// <summary>
        /// Responsible for calculation and interaction with URLs.
        /// </summary>
        private readonly IUrlService _urlService;

        /// <summary>
        /// Relating to the <see cref="Revision"/> under collaboration.
        /// </summary>
        private DocumentCollaboration _documentCollaboration = default(DocumentCollaboration);

        /// <summary>
        /// Local store of the <see cref="CollaborationChangeReason"/>/
        /// </summary>
        private CollaborationChangeReason _changeReason = default(CollaborationChangeReason);

        /// <summary>
        /// Contains the reason for collaboration termination <see cref="CollaborationChangeReason"/>.
        /// </summary>
        private string _changeReasonDisplayName = default(string);

        /// <summary>
        /// The optional custom message to include when starting a collaboration.
        /// </summary>
        private string _customMessage = default(string);

        /// <summary>
        /// The optional new <see cref="Collaborator"/> to use when adding new <see cref="Collaborator"/> entities.
        /// </summary>
        private IEnumerable<Collaborator> _newCollaborators = new List<Collaborator>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CollaborationMailSender"/> class.
        /// </summary>
        /// <param name="notificationService">Build with <see cref="INotificationService"/> to enable sending notifications.</param>
        /// <param name="urlService">The service for interaction with URL entities.</param>
        public CollaborationMailSender(
            INotificationService notificationService,
            IUrlService urlService)
        {
            _notificationService = notificationService;
            _urlService = urlService;
        }

        /// <summary>
        /// Set the <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="documentCollaboration">The <see cref="DocumentCollaboration"/> to use.</param>
        /// <returns>This <see cref="CollaborationMailSender"/>.</returns>
        public ICollaborationMailSender SetDocumentCollaboration(DocumentCollaboration documentCollaboration)
        {
            _documentCollaboration = documentCollaboration;
            return this;
        }

        /// <summary>
        /// Set the collaboration termination reason.
        /// </summary>
        /// <param name="changeReason">Reason for ending the collaboration.</param>
        /// <returns>This <see cref="CollaborationMailSender"/>.</returns>
        public ICollaborationMailSender SetReason(CollaborationChangeReason changeReason)
        {
            _changeReasonDisplayName = EnumHelper.GetValueDisplayName<CollaborationChangeReason>(changeReason);
            _changeReason = changeReason;
            return this;
        }

        /// <summary>
        /// Set a custom message to send in the email to the Collaboration.
        /// </summary>
        /// <param name="message">The message to send.</param>
        /// <returns>This object.</returns>
        public ICollaborationMailSender SetCustomMessage(string message)
        {
            _customMessage = message;
            return this;
        }

        /// <summary>
        /// Set a list of new <see cref="Collaborator"/> entities for the <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="newCollaborators">The <see cref="Collaborator"/> entities added to the <see cref="DocumentCollaboration"/>.</param>
        /// <returns>This object.</returns>
        public ICollaborationMailSender SetNewCollaborators(IEnumerable<Collaborator> newCollaborators)
        {
            _newCollaborators = newCollaborators;
            return this;
        }

        /// <summary>
        /// Send the appropriate notification to all collaborators.
        /// </summary>
        /// <param name="currentUser">The current user.</param>
        public void NotifyCollaborators(User currentUser)
        {
            // Validate builder.
            ValidateBuilder();

            // Send notification to each collaborator.
            foreach (var collaborator in _documentCollaboration.Collaborators)
            {
                // Skip if collaborator is current user or the a new collaborator.
                if (currentUser == null || currentUser.Id != collaborator.User.Id || !_newCollaborators.Any(collab => currentUser.Id == collab.Id))
                {
                    var notificationMessage = DetermineSetNotificationMessage(collaborator.User);
                    _notificationService.SendNotification(
                        collaborator.User,
                        _documentCollaboration.Revision.Document.Group,
                        Notification.Categories.Action,
                        notificationMessage,
                        "Documents",
                        "Document",
                        _documentCollaboration.Revision.Document.Id);
                }
            }

            // Notify new collaboraters
            foreach (var collaborator in _newCollaborators)
            {
                var notificationMessage = DetermineSetNotificationMessage(collaborator.User, CollaborationChangeReason.NewCollaboration);
                _notificationService.SendNotification(
                    collaborator.User,
                    _documentCollaboration.Revision.Document.Group,
                    Notification.Categories.Action,
                    notificationMessage,
                    "Documents",
                    "Document",
                    _documentCollaboration.Revision.Document.Id);
            }

            // Also notify originator (skip if is current user)?
            if (currentUser == null || currentUser.Id != _documentCollaboration.OriginatorUser.Id)
            {
                NotifyOriginator();
            }

            // Reset the builder.
            ResetBuilder();
        }

        /// <summary>
        /// Gets and notifies all the Head of Delegations for the collaborators in the given <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="collaborators">The collaborators to notify the head of delegations for.</param>
        public void NotifyHeadOfDelegatesNewCollaborators(IEnumerable<Collaborator> collaborators)
        {
            ValidateBuilder();

            var userCollaborators = collaborators
                .Where(collaborator => collaborator.User.GetGroupsWithRole(AccountRole.User).Any());

            // Retrieve the head of delegations for the provided collaborators.
            var headOfDelegations = userCollaborators
                .SelectMany(collaborator => collaborator.User.GetHeadOfDelegates())
                .DistinctBy(account => account.User);

            foreach (var headOfDelegation in headOfDelegations)
            {
                // For each of the head of delegations, retrieve the collaborators for them.
                var collaboratorsForHod = userCollaborators
                    .Where(m => m.User.IsHodForUser(headOfDelegation.User))
                    .Distinct()
                    .ToList();

                if (collaboratorsForHod.Any())
                {
                    // Send the notification message for the head of delegation.
                    var notificationMessage = NewCollaboratorsForHod(collaboratorsForHod);
                    _notificationService.SendNotification(
                        headOfDelegation.User,
                        headOfDelegation.Group,
                        Notification.Categories.Information,
                        notificationMessage);
                }
            }

            // Reset the builder.
            ResetBuilder();
        }

        /// <summary>
        /// Send the appropriate notification to the collaboration originator.
        /// </summary>
        public void NotifyOriginator()
        {
            // Validate builder.
            ValidateBuilder();

            // Send notification to originator.
            var notificationMessage = DetermineSetNotificationMessage(_documentCollaboration.OriginatorUser);
            _notificationService.SendNotification(
                _documentCollaboration.OriginatorUser,
                _documentCollaboration.Revision.Document.Group,
                Notification.Categories.Action,
                notificationMessage,
                "Documents",
                "Document",
                _documentCollaboration.Revision.Document.Id);

            // Reset the builder.
            ResetBuilder();
        }

        /// <summary>
        /// Notify all collaborators/originator of a collaboration that a new message has been added.
        /// </summary>
        /// <param name="message">Message that has been added to the collaboration.</param>
        /// <param name="currentUser">The current user.</param>
        public void NotifyNewMessage(CollaborationMessage message, User currentUser)
        {
            // Check message is valid.
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message), $"{nameof(message)} cannot be null.");
            }

            // Fetch the users to send the message to.
            var users = message.Collaboration.Collaborators.Select(collaborator => collaborator.User).ToList();
            users.Add(message.Collaboration.OriginatorUser);

            // Remove the current user, as they are the one sending the message.
            users.Remove(currentUser);

            // Form the message to send.
            var notificationMessage = string.Format(
                NewCollaborationMessageBody,
                $"{message.Author.FirstName} {message.Author.LastName}",
                message.Collaboration.Revision.Document.DocumentName,
                message.TimeSubmitted.ToLongTimeString());

            // Send the message to the users.
            foreach (var user in users)
            {
                _notificationService.SendNotification(
                    user,
                    message.Collaboration.Revision.Document.Group,
                    Notification.Categories.Information,
                    notificationMessage,
                    "Documents",
                    "Document",
                    message.Collaboration.Revision.Document.Id);
            }
        }

        /// <summary>
        /// Figures out what notification message to send based on the <see cref="CollaborationChangeReason"/>.
        /// </summary>
        /// <param name="user">User to send notifications to.</param>
        /// <param name="reason">Optional parameter to use instead of current change reason</param>
        /// <returns>The notification message to use.</returns>
        private string DetermineSetNotificationMessage(User user, [Optional]CollaborationChangeReason reason)
        {
            var notificationMessage = string.Empty;

            var changeReason = (reason == 0) ? _changeReason : reason;

            switch (changeReason)
            {
                case CollaborationChangeReason.OriginatorStoppedCollaboration:
                case CollaborationChangeReason.CollaborationExpired:
                    notificationMessage = CollaborationEnded();
                    break;
                case CollaborationChangeReason.NewCollaboration:
                    notificationMessage = CollaborationStarted(user);
                    break;
                case CollaborationChangeReason.NewCollaborators:
                    notificationMessage = NewCollaborators();
                    break;
                case CollaborationChangeReason.OriginatorWantsToStopCollaboration:
                    notificationMessage = OriginatorWantsToEndCollaboration();
                    break;
                case CollaborationChangeReason.CollaborationExtended:
                    notificationMessage = CollaborationExtended();
                    break;
                case CollaborationChangeReason.CollaborationDueToExpire:
                    notificationMessage = CollaborationDueToExpire();
                    break;
                case CollaborationChangeReason.CollaborationAcknowledgedToExpire:
                    notificationMessage = CollaborationAcknowledgedToExpire();
                    break;
                case CollaborationChangeReason.NewCheckIn:
                    notificationMessage = NewCheckIn();
                    break;
                case CollaborationChangeReason.CheckOutDiscarded:
                    notificationMessage = CheckOutDiscarded();
                    break;
                default:
                    notificationMessage = CollaborationActioned();
                    break;
            }

            return notificationMessage;
        }

        /// <summary>
        /// Resets all the internal properties of the builder, ready for reuse.
        /// </summary>
        private void ResetBuilder()
        {
            _documentCollaboration = default(DocumentCollaboration);
            _changeReasonDisplayName = default(string);
            _changeReason = default(CollaborationChangeReason);
            _customMessage = default(string);
            _newCollaborators = new List<Collaborator>();
        }

        /// <summary>
        /// Validate the builder settings.
        /// </summary>
        private void ValidateBuilder()
        {
            // Check the document collaboration has been set.
            if (_documentCollaboration == null)
            {
                throw new BuilderException("You must set a document collaboration.", nameof(_documentCollaboration));
            }

            // Check the document collaboration has some collaborators!
            if (_documentCollaboration.Collaborators.Any() == false)
            {
                throw new ArgumentException("Collaborators cannot be empty.");
            }

            // Check the reason has been set.
            if (_changeReason == default(CollaborationChangeReason))
            {
                throw new BuilderException("You must set a change reason.", nameof(_changeReason));
            }
        }

        /// <summary>
        /// Email body message for collaborations that have expired.
        /// </summary>
        /// <returns>Message body.</returns>
        private string CollaborationEnded()
        {
            return string.Format(
                @"Collaboration on document: {0} has ended. Collaboration on document has ended for the following reason: {1}",
                _documentCollaboration.Revision.Document.DocumentName,
                _changeReasonDisplayName);
        }

        /// <summary>
        /// Email body message for check outs that have been discarded.
        /// </summary>
        /// <returns>Message body.</returns>
        private string CheckOutDiscarded()
        {
            return string.Format(
                @"Check out on document: {0}. Has been discarded.", _documentCollaboration.Revision.Document.DocumentName);
        }

        /// <summary>
        /// Email body message for collaborations that have been started.
        /// </summary>
        /// <param name="user">User to send notifications to.</param>
        /// <returns>Message body.</returns>
        private string CollaborationStarted(User user)
        {
            var stringBuilder = new StringBuilder();

            // Fetch the collaboration details.
            var collaboratorDetails = _documentCollaboration.Collaborators.SingleOrDefault(collaborator => collaborator.User.Id == user.Id);

            // Main body content.
            var mainBody = string.Format(
                @"You've been invited to collaborate on document: {0}. Collaboration on this document will end on the {1}.",
                _documentCollaboration.Revision.Document.DocumentName,
                _documentCollaboration.TargetEndDate.ToLongDateString());
            if (collaboratorDetails != default(Collaborator))
            {
                mainBody += string.Format(
                    " You have been allocated {0} access to the document.",
                    GetDisplayTextForCollaborationRight(collaboratorDetails));
            }

            stringBuilder.AppendLine(mainBody);

            // Add custom message?
            if (string.IsNullOrEmpty(_customMessage) == false)
            {
                stringBuilder.AppendLine(_customMessage);
            }

            return stringBuilder.ToString();
        }

        /// <summary>
        /// Email message body for a <see cref="DocumentCollaboration"/> being extended.
        /// </summary>
        /// <returns>A message body for a <see cref="DocumentCollaboration"/> being extended.</returns>
        private string CollaborationExtended()
        {
            var stringBuilder = new StringBuilder();
            var mainBody = $"Collaboration on Document " +
                $"{_documentCollaboration.Revision.Document.DocumentName} has been automatically extended to " +
                $"{_documentCollaboration.TargetEndDate.ToLongDateString()}. " +
                $"This is due to the target end date being exceeded.";

            stringBuilder.AppendLine(mainBody);

            return stringBuilder.ToString();
        }

        /// <summary>
        /// Retrieve the email body message for when <see cref="Collaborator"/> entities are added to a <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <returns>The email.</returns>
        private string NewCollaborators()
        {
            var stringBuilder = new StringBuilder();

            // Main body content.
            stringBuilder.AppendLine($"New collaborators have been added to the collaboration on document {_documentCollaboration.Revision.Document.DocumentName}:");
            stringBuilder.AppendLine();
            stringBuilder.AppendLine();

            _newCollaborators.ToList().ForEach(collaborator =>
            {
                stringBuilder.AppendLine($"{collaborator.User.DisplayName} - Access Right {GetDisplayTextForCollaborationRight(collaborator)}");
            });

            stringBuilder.AppendLine();

            return stringBuilder.ToString();
        }

        /// <summary>
        /// Email body message for when the collaborator wants to end the collaboration.
        /// </summary>
        /// <returns>Message body.</returns>
        private string OriginatorWantsToEndCollaboration()
        {
            return string.Format(
                @"{0} on document: {1}. Please either check in your edited copy or discard your checkout.",
                _changeReasonDisplayName,
                _documentCollaboration.Revision.Document.DocumentName);
        }

        /// <summary>
        /// Email body message for when the document has been updated via a new check in by a collaborator or originator.
        /// </summary>
        /// <returns>Message body.</returns>
        private string NewCheckIn()
        {
            return string.Format(
                @"New check in on document: {0}.", _documentCollaboration.Revision.Document.DocumentName);
        }

        /// <summary>
        /// Email body message for collaborations that have been actioned (generic).
        /// </summary>
        /// <returns>Message body.</returns>
        private string CollaborationActioned()
        {
            return string.Format(
                "Collaboration on document: {0} has been actioned by the collaborator.",
                _documentCollaboration.Revision.Document.DocumentName);
        }

        /// <summary>
        /// Email body message for <see cref="DocumentCollaboration"/> that are due to expire.
        /// </summary>
        /// <returns>The message body.</returns>
        private string CollaborationDueToExpire()
        {
            var stringBuilder = new StringBuilder();
            stringBuilder.AppendLine($"Collaboration on document {_documentCollaboration.Revision.Document.DocumentName} is due to expire.");
            stringBuilder.AppendLine($"You must acknowledge or extend it. It is due to expire on { _documentCollaboration.TargetEndDate.ToLongDateString()}.");
            stringBuilder.AppendLine("Use the following link to extend or acknowledge the collaboration: ");
            stringBuilder.Append(_urlService.GetAbsoluteUrl("Documents", "Document", new { id = _documentCollaboration.Revision.Document.Id }));

            return stringBuilder.ToString();
        }

        /// <summary>
        /// Email body message for <see cref="DocumentCollaboration"/> that are acknowledged to expire.
        /// </summary>
        /// <returns>The message body.</returns>
        private string CollaborationAcknowledgedToExpire()
        {
            var stringBuilder = new StringBuilder();
            stringBuilder.AppendLine($"Collaboration on document {_documentCollaboration.Revision.Document.DocumentName} has been acknowledged for expiration by the originator.");
            stringBuilder.AppendLine();
            stringBuilder.AppendLine($"Collaboration will now expire on {_documentCollaboration.TargetEndDate.ToLongDateString()}");

            return stringBuilder.ToString();
        }

        /// <summary>
        /// Email body message for <see cref="Collaborator"/> entities.
        /// </summary>
        /// <param name="collaborators">The collaborators that have been added.</param>
        /// <returns>The message body.</returns>
        private string NewCollaboratorsForHod(List<Collaborator> collaborators)
        {
            var stringBuilder = new StringBuilder();
            stringBuilder.Append($"The following user{(collaborators.Count > 1 ? "s" : string.Empty)} {(collaborators.Count > 1 ? "have" : "has")} been invited to" +
                $" collaborate on document {_documentCollaboration.Revision.Document.DocumentName}.");
            stringBuilder.AppendLine();
            stringBuilder.AppendLine();
            collaborators.ForEach(collaborator => stringBuilder.AppendLine(collaborator.User.DisplayName));
            stringBuilder.AppendLine();
            stringBuilder.AppendLine();
            stringBuilder.AppendLine("You have been notified as their Head of Delegation.");

            return stringBuilder.ToString();
        }

        /// <summary>
        /// Gets the display text for the collaboration right.
        /// </summary>
        /// <param name="collaborator">The collaborator to use.</param>
        /// <returns>The formatted text.</returns>
        private string GetDisplayTextForCollaborationRight(Collaborator collaborator)
        {
            var fieldInfo = collaborator.CollaborationRight.GetType().GetField(collaborator.CollaborationRight.ToString());

            var descriptionAttributes = fieldInfo.GetCustomAttributes(
                typeof(DisplayAttribute),
                false) as DisplayAttribute[];

            if (descriptionAttributes == null)
            {
                return string.Empty;
            }

            return (descriptionAttributes.Length > 0) ? descriptionAttributes[0].Name : collaborator.CollaborationRight.ToString();
        }
    }
}
