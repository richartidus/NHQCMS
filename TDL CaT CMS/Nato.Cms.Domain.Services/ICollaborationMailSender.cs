using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.Domain.Services
{
    /// <summary>
    /// Responsible for sending collaboration notifications
    /// </summary>
    public interface ICollaborationMailSender
    {
        /// <summary>
        /// Set the <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="documentCollaboration">The <see cref="DocumentCollaboration"/> to use.</param>
        /// <returns>This <see cref="ICollaborationMailSender"/>.</returns>
        ICollaborationMailSender SetDocumentCollaboration(DocumentCollaboration documentCollaboration);

        /// <summary>
        /// Set the collaboration termination reason.
        /// </summary>
        /// <param name="changeReason">Reason for ending the collaboration.</param>
        /// <returns>This <see cref="ICollaborationMailSender"/>.</returns>
        ICollaborationMailSender SetReason(CollaborationChangeReason changeReason);

        /// <summary>
        /// Set the new <see cref="Collaborator"/> entities.
        /// </summary>
        /// <param name="newCollaborators">The newly added <see cref="Collaborator"/> entities.</param>
        /// <returns>This <see cref="ICollaborationMailSender"/>.</returns>
        ICollaborationMailSender SetNewCollaborators(IEnumerable<Collaborator> newCollaborators);

        /// <summary>
        /// Set a custom message to send in the email to the Collaboration.
        /// </summary>
        /// <param name="message">The message to send.</param>
        /// <returns>This object.</returns>
        ICollaborationMailSender SetCustomMessage(string message);

        /// <summary>
        /// Gets all the Head of Delegations for the given <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="collaboration">The collaboration to get the Head of Delegations for.</param>
        void NotifyHeadOfDelegatesNewCollaboration(DocumentCollaboration collaboration);

        /// <summary>
        /// Gets and notifies all the Head of Delegations for the new collaborators in the given list of <see cref="User"/>s.
        /// </summary>
        /// <param name="collaboration">The collaboration in context of the notification.</param>
        /// <param name="collaborators">The new collaborators to get the Head of Delegations for.</param>
        void NotifyHeadOfDelegatesNewCollaborators(DocumentCollaboration collaboration, List<Collaborator> collaborators);

        /// <summary>
        /// Send the appropriate notification to all collaborators.
        /// </summary>
        /// <param name="currentUser">The current user.</param>
        void NotifyCollaborators(User currentUser);

        /// <summary>
        /// Send the appropriate notification to the collaboration originator.
        /// </summary>
        void NotifyOriginator();

        /// <summary>
        /// Notify all collaborators/originator of a collaboration that a new message has been added.
        /// </summary>
        /// <param name="message">Message that has been added to the collaboration.</param>
        /// <param name="currentUser">The current user.</param>
        void NotifyNewMessage(CollaborationMessage message, User currentUser);

        /// <summary>
        /// Notifies all the head of delegations passed in.
        /// </summary>
        /// <param name="users">The head of delegations to notify.</param>
        void NotifyHeadOfDelegates(List<User> users);
    }
}
