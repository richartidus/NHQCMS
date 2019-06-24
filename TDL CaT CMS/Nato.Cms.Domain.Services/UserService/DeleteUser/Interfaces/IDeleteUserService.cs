using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DeleteUser.Enums;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserService"/>.
    /// </summary>
    public interface IDeleteUserService
    {
        /// <summary>
        /// Method for returning <see cref="IDeleteUserRequest"/>s.
        /// </summary>
        /// <param name="type">The <see cref="DeleteUserRequestType"/> to get the <see cref="IDeleteUserRequest"/> for.</param>
        /// <param name="userBeingDeleted">The <see cref="User"/> being deleted.</param>
        /// <returns>A <see cref="IDeleteUserRequest"/> for the given <see cref="DeleteUserRequestType"/> and <see cref="User"/>.</returns>
        IDeleteUserRequest GetDeleteUserRequest(DeleteUserRequestType type, User userBeingDeleted);

        /// <summary>
        /// Method for assigning a new document originator user.
        /// </summary>
        /// <param name="imsDocument">The document to assign a new originator user for.</param>
        /// <param name="user">The user to assign to the document as the new originator user.</param>
        void AssignNewDocumentOriginatorUser(ImsDocument imsDocument, User user);

        /// <summary>
        /// Method for assigning a new group manager.
        /// </summary>
        /// <param name="group">The group to assign a new group manager for.</param>
        /// <param name="oldManagerUser">Old group manager user.</param>
        /// <param name="newManagerUser">New group manager user.</param>
        void AssignNewGroupManagerUser(Group group, User oldManagerUser, User newManagerUser);

        /// <summary>
        /// Method for assigning a new group head of delegation.
        /// </summary>
        /// <param name="group">The group to assign a new head of delegation for.</param>
        /// <param name="oldHoDUser">Old group head of delegation user.</param>
        /// <param name="newHoDUser">New group head of delegation user.</param>
        void AssignNewHeadOfDelegationUser(Group group, User oldHoDUser, User newHoDUser);

        /// <summary>
        /// Method for assigning a new <see cref="DocumentCollaboration.OriginatorUser"/>.
        /// </summary>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> to reassign the <see cref="DocumentCollaboration.OriginatorUser"/> for.</param>
        /// <param name="user">The <see cref="User"/> to reassign the <see cref="DocumentCollaboration.OriginatorUser"/> for.</param>
        void AssignNewCollaborationOriginatorUser(DocumentCollaboration collaboration, User user);

        /// <summary>
        /// Method for getting all the documents that the given user is the originator of.
        /// </summary>
        /// <param name="user">The user to get all the documents that they are the originator of.</param>
        /// <returns>All the documents that the given user is the originator of.</returns>
        IEnumerable<ImsDocument> GetOriginatorUserDocuments(User user);

        /// <summary>
        /// Method for deleting a <see cref="User"/>.
        /// </summary>
        /// <param name="userToDelete">The <see cref="User"/> to delete.</param>
        void DeleteUser(User userToDelete);

        /// <summary>
        /// Method for checking to see if a user can be deleted (I.E. all actions have been resolved).
        /// </summary>
        /// <param name="user">The user to check.</param>
        /// <returns>True if the user can be deleted.</returns>
        bool CanUserBeDeleted(User user);
    }
}
