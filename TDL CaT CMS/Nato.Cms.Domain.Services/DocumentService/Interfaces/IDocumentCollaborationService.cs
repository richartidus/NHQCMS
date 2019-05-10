using System;
using System.Collections.Generic;
using System.Linq;
using Hangfire;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Models.Collaborations;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.DocumentService.Interfaces
{
    /// <summary>
    /// Interface for services that interact with <see cref="DocumentCollaboration"/> entities.
    /// </summary>
    public interface IDocumentCollaborationService : IBaseDbEntityService<DocumentCollaboration>
    {
        /// <summary>
        /// Method for getting all the open <see cref="DocumentCollaboration"/>(s) where the given <see cref="User"/> is the <see cref="DocumentCollaboration.OriginatorUser"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="DocumentCollaboration"/>(s).</param>
        /// <returns>All the <see cref="DocumentCollaboration"/>(s) where the given <see cref="User"/> is the <see cref="DocumentCollaboration.OriginatorUser"/>.</returns>
        IEnumerable<DocumentCollaboration> GetAllOpenCollaborationsForOriginator(User user);

        /// <summary>
        /// Acknowledge a <see cref="DocumentCollaboration"/>, allowing it to expire.
        /// </summary>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> that is due to expire.</param>
        /// <param name="currentUser">The <see cref="User"/> that is performing the action.</param>
        void AcknowledgeCollaboration(DocumentCollaboration collaboration, User currentUser);

        /// <summary>
        /// Method for determining whether a <see cref="DocumentCollaboration"/> exists for the given <see cref="Document"/>.
        /// </summary>
        /// <param name="document">The <see cref="Document"/> to check <see cref="DocumentCollaboration"/> for.</param>
        /// <returns>True if there is a <see cref="DocumentCollaboration"/> for the given <see cref="Document"/>.</returns>
        bool HasCollaboration(Document document);

        /// <summary>
        /// Add a message to a collaboration.
        /// </summary>
        /// <param name="collaboration">The collaboration to add the message to.</param>
        /// <param name="message">Message to add to the collaboration.</param>
        /// <param name="currentUser">The user who created the message.</param>
        void AddMessageToCollaboration(DocumentCollaboration collaboration, string message, User currentUser);

        /// <summary>
        /// Add a list of <see cref="Collaborator"/> entities to a <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="collaborators">The <see cref="Collaborator"/> entities to add to the <see cref="DocumentCollaboration"/>.</param>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> to add to the <see cref="Collaborator"/>.</param>
        void AddCollaborators(IEnumerable<Collaborator> collaborators, DocumentCollaboration collaboration);

        /// <summary>
        /// Ends the collaboration in the CMS.
        /// </summary>
        /// <param name="documentCollaboration">List of collaborations to update in the database.</param>
        /// <param name="reason">Reason that the collaboration has ended.</param>
        /// <param name="currentUser">The current user performing the action.</param>
        void EndCollaboration(DocumentCollaboration documentCollaboration, CollaborationChangeReason reason, User currentUser = null);

        /// <summary>
        /// Stop collaboration for all documents that have exceeded the <see cref="DocumentCollaboration"/> TargetEndDate.
        /// </summary>
        [AutomaticRetry(Attempts = 0)]
        void ExtendElapsedCollaborations();

        /// <summary>
        /// Send a message to a collaborator that the originator wishes to end the collaboration.
        /// </summary>
        /// <param name="documentCollaboration">Collaboration that is to be ended.</param>
        /// <param name="reason">The reason that the caller wishes to end the collaboration.</param>
        /// <param name="currentUser">The current user performing the action.</param>
        void NotifyIntentionToStopCollaboration(DocumentCollaboration documentCollaboration, CollaborationChangeReason reason, User currentUser);

        /// <summary>
        /// Starts a phase of a collaboration on a document revision.
        /// </summary>
        /// <param name="collaborationDetails">The details of the collaboration.</param>
        /// <param name="currentUser">The current user performing the action.</param>
        /// <returns>Created collaboration document.</returns>
        DocumentCollaboration StartCollaboration(NewCollaborationDetails collaborationDetails, User currentUser);

        /// <summary>
        /// Returns a boolean value as to whether the provided <see cref="User"/> is the originator
        /// of the provided <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="documentCollaboration">The <see cref="DocumentCollaboration"/> for originator check.</param>
        /// <param name="currentUser">The current <see cref="User"/> for the originator check.</param>
        /// <returns>A boolean value as to whether the provided <see cref="User"/> is the originator.</returns>
        bool IsOriginator(DocumentCollaboration documentCollaboration, User currentUser);

        /// <summary>
        /// Creates a Query that collects Collaborators for user as Collaborator.
        /// </summary>
        /// <param name="user">The User to get the collaborations for.</param>
        /// <returns>Collaborations for a user as Collaborator.</returns>
        IQueryable<DocumentCollaboration> GetActiveForUserAsCollaborator(User user);

        /// <summary>
        /// Creates a Query that collects Collaborators for user as Collaborator.
        /// </summary>
        /// <param name="user">The User to get the collaborations for.</param>
        /// <param name="group">The Group to get the collaborations for.</param>
        /// <returns>Collaborations for a user in a group as Collaborator.</returns>
        IQueryable<DocumentCollaboration> GetActiveForUserAsCollaboratorGroup(User user, Group group);

        /// <summary>
        /// Creates a Query that collects Collaborators for user as Originator.
        /// </summary>
        /// <param name="user">The User to get the collaborations for.</param>
        /// <returns>Collaborations for a user as Originator.</returns>
        IQueryable<DocumentCollaboration> GetActiveForUserAsOriginator(User user);

        /// <summary>
        /// Creates a Query that collects Collaborators for user as Originator.
        /// </summary>
        /// <param name="user">The User to get the collaborations for.</param>
        /// <param name="group">The Group to get the collaborations for.</param>
        /// <returns>Collaborations for a user in a group as Originator.</returns>
        IQueryable<DocumentCollaboration> GetActiveForUserAsOriginatorGroup(User user, Group group);

        /// <summary>
        /// Extends a collaboration to a new target end date.
        /// </summary>
        /// <param name="documentCollaboration">The collaboration to extend.</param>
        /// <param name="newTargetEndDate">New target end date for the collaboration.</param>
        /// <param name="currentUser">The user to send out collaborator notifications with.</param>
        void ExtendCollaboration(DocumentCollaboration documentCollaboration, DateTime newTargetEndDate, User currentUser);
    }
}
