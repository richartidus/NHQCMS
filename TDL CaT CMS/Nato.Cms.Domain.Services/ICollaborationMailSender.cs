using System.Collections.Generic;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services
{
    /// <summary>
    /// Responsible for sending collaboration notifications
    /// </summary>
    public interface ICollaborationMailSender
    {
        /// <summary>
        /// Notify all collaborators of a collaboration that a new message has been added.
        /// </summary>
        /// <param name="message">Message that has been added to the collaboration.</param>
        /// <param name="collaborators">Collaborators that are to be notified.</param>
        void NotifyCollaboratorsOfNewMessage(CollaborationMessage message, IEnumerable<Collaborator> collaborators);

        /// <summary>
        /// If the automatic collaboration ending fails, notify a given user
        /// </summary>
        /// <param name="user">Typically a Super User</param>
        void NotifyOfAutomaticCollaborationEndFailure(User user);

        /// <summary>
        /// Notify the user who started collaboration that the originator has actioned their check out
        /// </summary>
        void NotifyOriginator();

        /// <summary>
        /// Send the notification to the user
        /// </summary>
        void Send();

        /// <summary>
        /// State the user who has the document checked out
        /// </summary>
        /// <param name="user">User who has the document checked out</param>
        /// <returns>This <see cref="ICollaborationMailSender"/></returns>
        ICollaborationMailSender SetCheckedOutUser(User user);

        /// <summary>
        /// Set the Document Collaboration
        /// </summary>
        /// <param name="documentCollaboration">Containing the Collaborators for a Revision</param>
        /// <returns>This <see cref="ICollaborationMailSender"/></returns>
        ICollaborationMailSender SetDocumentCollaboration(DocumentCollaboration documentCollaboration);

        /// <summary>
        /// Set a custom message to send in the email to the Collaboration.
        /// </summary>
        /// <param name="message">The message to send.</param>
        /// <returns>This object.</returns>
        ICollaborationMailSender SetMessage(string message);

        /// <summary>
        /// Set the collaboration termination reason
        /// </summary>
        /// <param name="changeReason">Reason for ending the collaboration</param>
        /// <returns>This <see cref="ICollaborationMailSender"/></returns>
        ICollaborationMailSender SetReason(CollaborationChangeReason changeReason);
    }
}