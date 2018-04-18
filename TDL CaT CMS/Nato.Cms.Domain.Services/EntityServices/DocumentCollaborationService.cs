using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// DocumentCollaborationService provides access to collect DocumentCollaborations.
    /// </summary>
    public class DocumentCollaborationService : BaseDbEntityService<DocumentCollaboration>, IDocumentCollaborationService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentCollaborationService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to access the database.</param>
        public DocumentCollaborationService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Creates a Query that collects Collaborators for user as Collaborator.
        /// </summary>
        /// <param name="user">The User to get the collaborations for.</param>
        /// <returns>Collaborations for a user as Collaborator</returns>
        public IQueryable<DocumentCollaboration> GetActiveForUserAsCollaborator(User user)
        {
            return GetAll()
                .Where(documentCollaboration =>
                    documentCollaboration.IsClosed == false &&
                    documentCollaboration.Collaborators.Any(collaborator => collaborator.User.Id == user.Id));
        }

        /// <summary>
        /// Creates a Query that collects Collaborators for user as Collaborator.
        /// </summary>
        /// <param name="user">The User to get the collaborations for.</param>
        /// <param name="group">The Group to get the collaborations for.</param>
        /// <returns>Collaborations for a user in a group as Collaborator</returns>
        public IQueryable<DocumentCollaboration> GetActiveForUserAsCollaboratorGroup(User user, Group group)
        {
            return GetActiveForUserAsCollaborator(user)
                    .Where(documentCollaboration => documentCollaboration.Revision.Document.Group.Id == group.Id);
        }

        /// <summary>
        /// Creates a Query that collects Collaborators for user as Originator.
        /// </summary>
        /// <param name="user">The User to get the collaborations for.</param>
        /// <returns>Collaborations for a user as Originator</returns>
        public IQueryable<DocumentCollaboration> GetActiveForUserAsOriginator(User user)
        {
            return GetAll()
                .Where(documentCollaboration =>
                    documentCollaboration.IsClosed == false &&
                    documentCollaboration.OriginatorUser.Id == user.Id);
        }

        /// <summary>
        /// Creates a Query that collects Collaborators for user as Originator.
        /// </summary>
        /// <param name="user">The User to get the collaborations for.</param>
        /// <param name="group">The Group to get the collaborations for.</param>
        /// <returns>Collaborations for a user in a group as Originator</returns>
        public IQueryable<DocumentCollaboration> GetActiveForUserAsOriginatorGroup(User user, Group group)
        {
            return GetActiveForUserAsOriginator(user)
                .Where(documentCollaboration => documentCollaboration.Revision.Document.Group.Id == group.Id);
        }
    }
}
