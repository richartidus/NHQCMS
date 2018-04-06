using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Interface for DocumentCollaborationService.
    /// </summary>
    public interface IDocumentCollaborationService
    {
        /// <summary>
        /// Creates a Query that collects Collaborators for user as Collaborator.
        /// </summary>
        /// <param name="user">The User to get the collaborations for.</param>
        /// <returns>Collaborations for a user as Collaborator</returns>
        IQueryable<DocumentCollaboration> GetActiveForUserAsCollaborator(User user);

        /// <summary>
        /// Creates a Query that collects Collaborators for user as Collaborator.
        /// </summary>
        /// <param name="user">The User to get the collaborations for.</param>
        /// <param name="group">The Group to get the collaborations for.</param>
        /// <returns>Collaborations for a user in a group as Collaborator</returns>
        IQueryable<DocumentCollaboration> GetActiveForUserAsCollaboratorGroup(User user, Group group);

        /// <summary>
        /// Creates a Query that collects Collaborators for user as Originator.
        /// </summary>
        /// <param name="user">The User to get the collaborations for.</param>
        /// <returns>Collaborations for a user as Originator</returns>
        IQueryable<DocumentCollaboration> GetActiveForUserAsOriginator(User user);

        /// <summary>
        /// Creates a Query that collects Collaborators for user as Originator.
        /// </summary>
        /// <param name="user">The User to get the collaborations for.</param>
        /// <param name="group">The Group to get the collaborations for.</param>
        /// <returns>Collaborations for a user in a group as Originator</returns>
        IQueryable<DocumentCollaboration> GetActiveForUserAsOriginatorGroup(User user, Group group);
    }
}
