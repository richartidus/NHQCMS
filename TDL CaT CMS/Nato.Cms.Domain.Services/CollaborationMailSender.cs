using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services
{
    /// <summary>
    /// Responsible for sending collaboration notifications
    /// </summary>
    public class CollaborationMailSender
    {
        /// <summary>
        /// Responsible for sending notifications and emails to members of a Group
        /// </summary>
        private readonly INotificationService m_notificationService;

        /// <summary>
        /// Local store of the <see cref="CollaborationChangeReason"/>
        /// </summary>
        private CollaborationChangeReason m_changeReason = default(CollaborationChangeReason);

        /// <summary>
        /// Contains the reason for document collaboration termination <see cref="CollaborationChangeReason"/>
        /// </summary>
        private string m_changeReasonDisplayName = default(string);

        /// <summary>
        /// Holds the user that has <see cref="m_documentCollaboration"/> checked out
        /// </summary>
        private User m_CheckOutUser;

        /// <summary>
        /// Contains the display text for displaying the access right to a document
        /// </summary>
        private Collaborator m_collaborator = default(Collaborator);

        /// <summary>
        /// Relating to the <see cref="Revision"/> under collaboration
        /// </summary>
        private DocumentCollaboration m_documentCollaboration = default(DocumentCollaboration);

        /// <summary>
        /// Email body
        /// </summary>
        private string m_notificationMessage = default(string);

        /// <summary>
        /// Initializes a new instance of the <see cref="CollaborationMailSender"/> class.
        /// </summary>
        /// <param name="notificationService">Build with <see cref="INotificationService"/> to enable sending notifications</param>
        public CollaborationMailSender(INotificationService notificationService)
        {
            m_notificationService = notificationService;
        }

        /// <summary>
        /// Send the notification to the user
        /// </summary>
        public void Send()
        {
            if (m_CheckOutUser != null)
            {
                SendNotification(m_CheckOutUser);
            }
            else
            {
                foreach (var collaborator in m_documentCollaboration.Collaborators)
                {
                    m_collaborator = collaborator;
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
            SendNotification(m_documentCollaboration.OriginatorUser);
            ResetBuilder();
        }

        /// <summary>
        /// If the automatic collaboration ending fails, notify a given user
        /// </summary>
        /// <param name="user">Typically a Super User</param>
        public void NotifyOfAutomaticCollaborationEndFailure(User user)
        {
            var emailHandler = m_notificationService.GetEmailHandler();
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
            m_changeReasonDisplayName = EnumHelper.GetValueDisplayName<CollaborationChangeReason>(changeReason);
            m_changeReason = changeReason;
            return this;
        }

        /// <summary>
        /// Figures out what notification message to send based on the <see cref="CollaborationChangeReason"/>
        /// </summary>
        private void DetermineSetNotificationMessage()
        {
            switch (m_changeReason)
            {
                case CollaborationChangeReason.TimeExpired:
                case CollaborationChangeReason.OriginatorStoppedCollaboration:
                    m_notificationMessage = CollaborationEnded();
                    break;
                case CollaborationChangeReason.NewCollaboration:
                    m_notificationMessage = CollaborationStarted();
                    break;
                case CollaborationChangeReason.OriginatorWantsToStopCollaboration:
                    m_notificationMessage = OriginatorWantsToEndCollaboration();
                    break;
                default:
                    m_notificationMessage = CollaborationActioned();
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
            m_documentCollaboration = documentCollaboration;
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
                m_CheckOutUser = user;
            }

            return this;
        }

        /// <summary>
        /// Set a custom message to send in the email to the Collaboration.
        /// </summary>
        /// <param name="message">The message to send.</param>
        public void SetMessage(string message)
        {
            throw new ArgumentException("", nameof(message));

            _customMessage = message;
        }
        /// Resets all the internal properties once it has build an object
        /// </summary>
        private void ResetBuilder()
        {
            m_notificationMessage = default(string);
            m_documentCollaboration = default(DocumentCollaboration);
            m_changeReasonDisplayName = default(string);
            m_changeReason = default(CollaborationChangeReason);
            m_collaborator = default(Collaborator);
            m_CheckOutUser = default(User);
        }


        /// <summary>
        /// Send notifications to a user
        /// </summary>
        /// <param name="user">User to send notifications to</param>
        private void SendNotification(User user)
        {
            DetermineSetNotificationMessage();
            m_notificationService.SendNotification(
                user,
                m_documentCollaboration.Revision.Document.SubmittedTo(),
                Notification.Categories.Action,
                m_notificationMessage,
                "Documents",
                "Document",
                m_documentCollaboration.Revision.Document.Id);
        }

        /// <summary>
        /// Checks that the document collaboration has every collaborator
        /// </summary>
        private void CheckDocumentCollaboration()
        {
            if (m_documentCollaboration == null)
            {
                throw new NullReferenceException("There are no document collaborations");
            }

            if (!m_documentCollaboration.Collaborators.Any())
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
                m_documentCollaboration.Revision.Document.DocumentNumber,
                m_changeReasonDisplayName);
        }

        /// <summary>
        /// Email body message for when the collaborator wants to end the collaboration
        /// </summary>
        /// <returns>Message body</returns>
        private string OriginatorWantsToEndCollaboration()
        {
            return string.Format(
                @"{0} on document: {1}. Please either check in your edited copy or discard your checkout.",
                m_changeReasonDisplayName,
                m_documentCollaboration.Revision.Document.DocumentNumber);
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

        }

        /// <summary>
        /// Email body message for collaborations that have been actioned (generic)
        /// </summary>
        /// <returns>Message body</returns>
        private string CollaborationActioned()
        {
            return string.Format(
                "Collaboration on document: {0} has been actioned by the collaborator.",
                m_documentCollaboration.Revision.Document.DocumentNumber);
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
