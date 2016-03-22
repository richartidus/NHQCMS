using System;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Models.Domain;
using Nato.Cms.Domain.Services.UserService;
using System.Collections.Generic;

namespace Nato.Cms.Domain.Services
{
    /// <summary>
    /// Responsible for sending collaboration notifications
    /// </summary>
    public class CollaborationMailSender : ICollaborationMailSender
    {
        /// <summary>
        /// The subject line for when a new collaboration message has been created.
        /// </summary>
        private const string NewCollaborationMessageSubject = "[CMS System Alert] New Collaboration Message";

        /// <summary>
        /// The email content for when a new collaboraiton message has been created.
        /// </summary>
        private const string NewCollaborationMessageBody =
            @"{0} has added a new message for the collaboration on document: {1}, at {2}.";

        /// <summary>
        /// Responsible for sending notifications and emails to members of a Group
        /// </summary>
        private readonly INotificationService _notificationService;

        /// <summary>
        /// Local store of the <see cref="CollaborationChangeReason"/>
        /// </summary>
        private CollaborationChangeReason _changeReason = default(CollaborationChangeReason);

        /// <summary>
        /// Contains the reason for document collaboration termination <see cref="CollaborationChangeReason"/>
        /// </summary>
        private string _changeReasonDisplayName = default(string);

        /// <summary>
        /// Holds the user that has <see cref="_documentCollaboration"/> checked out
        /// </summary>
        private User _checkOutUser;

        /// <summary>
        /// Contains the display text for displaying the access right to a document
        /// </summary>
        private Collaborator _collaborator = default(Collaborator);

        /// <summary>
        /// Relating to the <see cref="Revision"/> under collaboration
        /// </summary>
        private DocumentCollaboration _documentCollaboration = default(DocumentCollaboration);

        /// <summary>
        /// Email body
        /// </summary>
        private string _notificationMessage = default(string);

        /// <summary>
        /// The optional custom message to include when starting a Collaboration.
        /// </summary>
        private string _customMessage = default(string);

        /// <summary>
        /// Initializes a new instance of the <see cref="CollaborationMailSender"/> class.
        /// </summary>
        /// <param name="notificationService">Build with <see cref="INotificationService"/> to enable sending notifications</param>
        public CollaborationMailSender(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        /// <summary>
        /// Send the notification to the user
        /// </summary>
        public void Send()
        {
            if (_checkOutUser != null)
            {
                SendNotification(_checkOutUser);
            }
            else
            {
                foreach (var collaborator in _documentCollaboration.Collaborators)
                {
                    _collaborator = collaborator;
                    SendNotification(collaborator.User);
                }
            }

            ResetBuilder();
        }

        /// <summary>
        /// Notify the user who started collaboration that the originator has actioned their check out
        /// </summary>
        public void NotifyOriginator()
        {
            SendNotification(_documentCollaboration.OriginatorUser);
            ResetBuilder();
        }

        /// <summary>
        /// If the automatic collaboration ending fails, notify a given user
        /// </summary>
        /// <param name="user">Typically a Super User</param>
        public void NotifyOfAutomaticCollaborationEndFailure(User user)
        {
            var emailHandler = _notificationService.GetEmailHandler();
            var email = emailHandler.NewMailMessageFromSystem(user.Email, user.AdditionalEmail);

            email.Subject = "[CMS System Alert] Failed to end collaborations that have expired!";
            email.Body = ExpiredCollaborationsFailedToStop();

            emailHandler.SendMessage(email);
        }

        /// <summary>
        /// Set the collaboration termination reason
        /// </summary>
        /// <param name="changeReason">Reason for ending the collaboration</param>
        /// <returns>This <see cref="CollaborationMailSender"/></returns>
        public CollaborationMailSender SetReason(CollaborationChangeReason changeReason)
        {
            _changeReasonDisplayName = EnumHelper.GetValueDisplayName<CollaborationChangeReason>(changeReason);
            _changeReason = changeReason;
            return this;
        }

        /// <summary>
        /// Figures out what notification message to send based on the <see cref="CollaborationChangeReason"/>
        /// </summary>
        private void DetermineSetNotificationMessage()
        {
            switch (_changeReason)
            {
                case CollaborationChangeReason.TimeExpired:
                case CollaborationChangeReason.OriginatorStoppedCollaboration:
                    _notificationMessage = CollaborationEnded();
                    break;
                case CollaborationChangeReason.NewCollaboration:
                    _notificationMessage = CollaborationStarted();
                    break;
                case CollaborationChangeReason.OriginatorWantsToStopCollaboration:
                    _notificationMessage = OriginatorWantsToEndCollaboration();
                    break;
                default:
                    _notificationMessage = CollaborationActioned();
                    break;
            }
        }

        /// <summary>
        /// Set the Document Collaboration
        /// </summary>
        /// <param name="documentCollaboration">Containing the Collaborators for a Revision</param>
        /// <returns>This <see cref="CollaborationMailSender"/></returns>
        public CollaborationMailSender SetDocumentCollaboration(DocumentCollaboration documentCollaboration)
        {
            _documentCollaboration = documentCollaboration;
            CheckDocumentCollaboration();
            return this;
        }

        /// <summary>
        /// State the user who has the document checked out
        /// </summary>
        /// <param name="user">User who has the document checked out</param>
        /// <returns>This <see cref="CollaborationMailSender"/></returns>
        public CollaborationMailSender SetCheckedOutUser(User user)
        {
            if (user != null)
            {
                _checkOutUser = user;
            }

            return this;
        }

        /// <summary>
        /// Set a custom message to send in the email to the Collaboration.
        /// </summary>
        /// <param name="message">The message to send.</param>
        /// <returns>This object.</returns>
        public CollaborationMailSender SetMessage(string message)
        {
            if (message == null)
            {
                _customMessage = string.Empty;
            }

            _customMessage = message;

            return this;
        }

        /// <summary>
        /// Notify all collaborators of a collaboration that a new message has been added.
        /// </summary>
        /// <param name="message">Message that has been added to the collaboration.</param>
        /// <param name="collaborators">Collaborators that are to be notified.</param>
        public void NotifyCollaboratorsOfNewMessage(CollaborationMessage message, IEnumerable<Collaborator> collaborators)
        {
            var emailHandler = _notificationService.GetEmailHandler();
            var authorName = $"{message.Author.FirstName} {message.Author.LastName}";
            foreach (var collaborator in collaborators)
            {
                _notificationMessage = string.Format(
                    NewCollaborationMessageBody,
                    authorName,
                    message.Collaboration.Revision.Document.DocumentNumber,
                    message.TimeSubmitted.ToLongTimeString());

                _notificationService.SendNotification(
                collaborator.User,
                message.Collaboration.Revision.Document.SubmittedTo(),
                Notification.Categories.Information,
                _notificationMessage,
                "Documents",
                "Document",
                message.Collaboration.Revision.Document.Id);
            }
        }

        /// <summary>
        /// Resets all the internal properties once it has build an object
        /// </summary>
        private void ResetBuilder()
        {
            _notificationMessage = default(string);
            _documentCollaboration = default(DocumentCollaboration);
            _changeReasonDisplayName = default(string);
            _changeReason = default(CollaborationChangeReason);
            _collaborator = default(Collaborator);
            _checkOutUser = default(User);
            _customMessage = default(string);
        }


        /// <summary>
        /// Send notifications to a user
        /// </summary>
        /// <param name="user">User to send notifications to</param>
        private void SendNotification(User user)
        {
            DetermineSetNotificationMessage();
            _notificationService.SendNotification(
                user,
                _documentCollaboration.Revision.Document.SubmittedTo(),
                Notification.Categories.Action,
                _notificationMessage,
                "Documents",
                "Document",
                _documentCollaboration.Revision.Document.Id);
        }

        /// <summary>
        /// Checks that the document collaboration has every collaborator
        /// </summary>
        private void CheckDocumentCollaboration()
        {
            if (_documentCollaboration == null)
            {
                throw new NullReferenceException("There are no document collaborations");
            }

            if (!_documentCollaboration.Collaborators.Any())
            {
                throw new ArgumentException("Collaborators cannot be empty");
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
                typeof(DisplayAttribute),
                false) as DisplayAttribute[];

            if (descriptionAttributes == null)
            {
                return string.Empty;
            }

            return (descriptionAttributes.Length > 0) ? descriptionAttributes[0].Name : right.ToString();
        }

        /// <summary>
        /// Email body message for collaborations that have expired
        /// </summary>
        /// <returns>Message body</returns>
        private string CollaborationEnded()
        {
            return string.Format(
                @"Collaboration on document: {0} has ended. Collaboration on document has ended for the following reason: {1}",
                _documentCollaboration.Revision.Document.DocumentNumber,
                _changeReasonDisplayName);
        }

        /// <summary>
        /// Email body message for when the collaborator wants to end the collaboration
        /// </summary>
        /// <returns>Message body</returns>
        private string OriginatorWantsToEndCollaboration()
        {
            return string.Format(
                @"{0} on document: {1}. Please either check in your edited copy or discard your checkout.",
                _changeReasonDisplayName,
                _documentCollaboration.Revision.Document.DocumentNumber);
        }

        /// <summary>
        /// Email body message for collaborations that have been started
        /// </summary>
        /// <returns>Message body</returns>
        private string CollaborationStarted()
        {
            var stringBuilder = new StringBuilder();

            var mainBody = string.Format(
                @"You've been invited to collaborate on document: {0}. Collaboration on this document will end on the {1}. You have been allocated {2} access to the document.",
                _documentCollaboration.Revision.Document.DocumentNumber,
                _documentCollaboration.TargetEndDate.ToLongDateString(),
                GetDisplayTextForCollaborationRight(_collaborator.CollaborationRight));

            stringBuilder.AppendLine(mainBody);

            if (!string.IsNullOrEmpty(_customMessage))
            {
                stringBuilder.AppendLine(_customMessage);
            }

            return stringBuilder.ToString();
        }

        /// <summary>
        /// Email body message for collaborations that have been actioned (generic)
        /// </summary>
        /// <returns>Message body</returns>
        private string CollaborationActioned()
        {
            return string.Format(
                "Collaboration on document: {0} has been actioned by the collaborator.",
                _documentCollaboration.Revision.Document.DocumentNumber);
        }

        /// <summary>
        /// Email body message for when the collaboration expired tool has failed
        /// </summary>
        /// <returns>Message body</returns>
        private string ExpiredCollaborationsFailedToStop()
        {
            return string.Format(
                "Automatic termination of collaboration failed" +
                Environment.NewLine +
                Environment.NewLine +
                "Please contact your system administrator");
        }
    }
}
