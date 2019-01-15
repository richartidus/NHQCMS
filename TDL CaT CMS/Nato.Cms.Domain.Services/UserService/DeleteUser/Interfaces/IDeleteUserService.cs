using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserService"/>.
    /// </summary>
    public interface IDeleteUserService
    {
        /// <summary>
        /// Method for getting the <see cref="DeleteUserGlobalRoleRequest"/> for the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="DeleteUserGlobalRoleRequest"/> for.</param>
        /// <returns>A built <see cref="DeleteUserGlobalRoleRequest"/>.</returns>
        DeleteUserGlobalRoleRequest GetGlobalRoleRequest(User user);

        /// <summary>
        /// Method for getting the <see cref="DeleteUserDocumentOriginatorRequest"/> for the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="DeleteUserDocumentOriginatorRequest"/> for.</param>
        /// <returns>A built <see cref="DeleteUserDocumentOriginatorRequest"/>.</returns>
        DeleteUserDocumentOriginatorRequest GetDocumentOriginatorRequest(User user);

        /// <summary>
        /// Method for getting the <see cref="DeleteUserHeadOfBranchRequest"/> for the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="DeleteUserHeadOfBranchRequest"/> for.</param>
        /// <returns>A built <see cref="DeleteUserHeadOfBranchRequest"/>.</returns>
        DeleteUserHeadOfBranchRequest GetHeadOfBranchRequest(User user);

        /// <summary>
        /// Method for getting the <see cref="DeleteUserLastGroupManagerRequest"/> for the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="DeleteUserLastGroupManagerRequest"/> for.</param>
        /// <returns>A built <see cref="DeleteUserLastGroupManagerRequest"/>.</returns>
        DeleteUserLastGroupManagerRequest GetLastGroupManagerRequest(User user);

        /// <summary>
        /// Method for getting the <see cref="DeleteUserLastHeadOfDelegationRequest"/> for the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="DeleteUserLastHeadOfDelegationRequest"/> for.</param>
        /// <returns>A built <see cref="DeleteUserLastHeadOfDelegationRequest"/>.</returns>
        DeleteUserLastHeadOfDelegationRequest GetLastHeadOfDelegationRequest(User user);

        /// <summary>
        /// Method for getting the <see cref="DeleteUserDocumentCheckedOutRequest"/> for the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="DeleteUserDocumentCheckedOutRequest"/> for.</param>
        /// <returns>A built <see cref="DeleteUserDocumentCheckedOutRequest"/>.</returns>
        DeleteUserDocumentCheckedOutRequest GetDocumentCheckedOutRequest(User user);

        /// <summary>
        /// Method for getting the <see cref="DeleteUserMeetingAttendeeRequest"/> for the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="DeleteUserMeetingAttendeeRequest"/> for.</param>
        /// <returns>A built <see cref="DeleteUserMeetingAttendeeRequest"/>.</returns>
        DeleteUserMeetingAttendeeRequest GetMeetingAttendeeRequest(User user);

        /// <summary>
        /// Method for getting the <see cref="DeleteUserOriginatorOfCollaborationRequest"/> for the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="DeleteUserOriginatorOfCollaborationRequest"/> for.</param>
        /// <returns>A built <see cref="DeleteUserOriginatorOfCollaborationRequest"/>.</returns>
        DeleteUserOriginatorOfCollaborationRequest GetOriginatorOfCollaborationRequest(User user);

        /// <summary>
        /// Method for getting all the eligible <see cref="User"/>s to be assigned as the new <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        /// <param name="imsDocument">The <see cref="ImsDocument"/> to assign a new <see cref="ImsDocument.OriginatingUser"/> to.</param>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>A list of eligible <see cref="User"/>s to be the new <see cref="ImsDocument.OriginatingUser"/>.</returns>
        List<User> GetUsersForNewDocumentOriginator(ImsDocument imsDocument, User user);

        /// <summary>
        /// Method for assigning a new document originator user.
        /// </summary>
        /// <param name="imsDocument">The document to assign a new originator user for.</param>
        /// <param name="user">The user to assign to the document as the new originator user.</param>
        void AssignNewDocumentOriginatorUser(ImsDocument imsDocument, User user);

        /// <summary>
        /// Method for assigning a new group manager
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
        /// Method for getting all the eligible <see cref="User"/>s to be assigned as the new <see cref="DocumentCollaboration.OriginatorUser"/>.
        /// </summary>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> to assign a new <see cref="DocumentCollaboration.OriginatorUser"/>.</param>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>A list of eligible <see cref="User"/>s to be the new <see cref="DocumentCollaboration.OriginatorUser"/>.</returns>
        IEnumerable<User> GetUsersForNewOriginatorOfCollaboration(DocumentCollaboration collaboration, User user);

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
