using System;
using System.Collections.Generic;
using Hangfire;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Models.Collaborations;

namespace Nato.Cms.Domain.Services.DocumentService.Interfaces
{
    /// <summary>
    /// Interface for services that interact with <see cref="DocumentCollaboration"/> entities.
    /// </summary>
    public interface ICollaborationService
    {
        /// <summary>
        /// Add a message to a collaboration.
        /// </summary>
        /// <param name="collaboration">The collaboration to add the message to.</param>
        /// <param name="message">Message to add to the collaboration.</param>
        /// <param name="user">The user who created the message.</param>
        void AddMessageToCollaboration(DocumentCollaboration collaboration, string message, User user);

        /// <summary>
        /// Send notification to super users if the automatic termination of collaboration fails
        /// </summary>
        void AlertSuperUsersOfFailure();

        /// <summary>
        /// Ends the collaboration in the CMS
        /// </summary>
        /// <param name="documentCollaboration">List of collaborations to update in the database</param>
        /// <param name="reason">Reason that the collaboration has ended.</param>
        void EndCollaboration(DocumentCollaboration documentCollaboration, CollaborationChangeReason reason);

        /// <summary>
        /// Stop collaboration for all documents that have exceeded the <see cref="DocumentCollaboration"/> TargetEndDate
        /// </summary>
        [AutomaticRetry(Attempts = 0)]
        void EndElapsedCollaborations();

        /// <summary>
        /// Send a message to a collaborator that the originator wishes to end the collaboration.
        /// </summary>
        /// <param name="documentCollaboration">Collaboration that is to be ended.</param>
        /// <param name="reason">The reason that the caller wishes to end the collaboration.</param>
        /// <param name="userCheckedOutTo">The user that the collaboration's document is checked out to currently.</param>
        void NotifyIntentionToStopCollaboration(DocumentCollaboration documentCollaboration, CollaborationChangeReason reason, User userCheckedOutTo);

        /// <summary>
        /// Starts a phase of a collaboration on a document revision
        /// </summary>
        /// <param name="collaborationDetails">The details of the collaboration.</param>
        /// <returns>Created collaboration document</returns>
        DocumentCollaboration StartCollaboration(NewCollaborationDetails collaborationDetails);
    }
}