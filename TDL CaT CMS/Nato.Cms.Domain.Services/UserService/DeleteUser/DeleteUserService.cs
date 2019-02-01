using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.MeetingServices.Interface;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser
{
    /// <summary>
    /// Service to handle user deletion.
    /// </summary>
    public class DeleteUserService : IDeleteUserService
    {
        /// <summary>
        /// The pipeline to the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Service for interaction with <see cref="Account"/> entities.
        /// </summary>
        private readonly IAccountService _accountService;

        /// <summary>
        /// Service for interaction with accounts in Extranet and Sharepoint.
        /// </summary>
        /// <remarks>Will be used to delete user from xtranet.</remarks>
        private readonly IMembershipService _membershipService;

        /// <summary>
        /// Service for interaction with <see cref="ImsDocument"/> entities.
        /// </summary>
        private readonly IImsDocumentService _imsDocumentService;

        /// <summary>
        /// Service for interaction with <see cref="User"/> entities.
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// Validator to validate that the user can be deleted.
        /// </summary>
        private readonly IDeleteUserRequestValidator _deleteUserRequestValidator;

        /// <summary>
        /// Permission checker to check user permissions.
        /// </summary>
        private readonly IPermissionChecker _permissionChecker;

        /// <summary>
        /// Service for interaction with <see cref="Notification"/> entities.
        /// </summary>
        private readonly INotificationService _notificationService;

        /// <summary>
        /// Service for interaction with <see cref="DocumentCollaboration"/> entities.
        /// </summary>
        private readonly IDocumentCollaborationService _documentCollaborationService;

        /// <summary>
        /// Service for interaction with <see cref="Group"/> entities.
        /// </summary>
        private readonly IGroupService _groupService;

        /// <summary>
        /// Service for interaction with <see cref="ICalendarEvent"/> properties.
        /// </summary>
        private readonly ICalendarService _calendarService;

        /// <summary>
        /// Service for interaction with <see cref="Meeting"/> entities.
        /// </summary>
        private readonly IMeetingService _meetingService;

        /// <summary>
        /// Service for interaction with <see cref="Meeting.Attendees"/> entities.
        /// </summary>
        private readonly IMeetingAttendeeService _meetingAttendeeService;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserGlobalRoleRequest"/>.
        /// </summary>
        private readonly IDeleteUserGlobalRoleRequestBuilder _globalRoleRequestBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserDocumentOriginatorRequest"/>.
        /// </summary>
        private readonly IDeleteUserDocumentOriginatorRequestBuilder _documentOriginatorRequestBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserHeadOfBranchRequest"/>.
        /// </summary>
        private readonly IDeleteUserHeadOfBranchRequestBuilder _headOfBranchRequestBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserLastGroupManagerRequest"/>.
        /// </summary>
        private readonly IDeleteUserLastGroupManagerRequestBuilder _lastGroupManagerRequestBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserLastHeadOfDelegationRequest"/>.
        /// </summary>
        private readonly IDeleteUserLastHeadOfDelegationRequestBuilder _lastHeadOfDelegationRequestBuilder;

        /// <summary>
        /// Builder for building a <see cref="IDeleteUserDocumentCheckedOutRequestBuilder"/>.
        /// </summary>
        private readonly IDeleteUserDocumentCheckedOutRequestBuilder _documentCheckedOutRequestBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserMeetingAttendeeRequest"/>.
        /// </summary>
        private readonly IDeleteUserMeetingAttendeeRequestBuilder _meetingAttendeeRequestBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserCollaborationOriginatorRequest"/>.
        /// </summary>
        private readonly IDeleteUserCollaborationOriginatorRequestBuilder _collaborationOriginatorRequestBuilder;

        /// <summary>
        /// Service for interaction with <see cref="ArchivedUserDetails"/> entities.
        /// </summary>
        private readonly IArchivedUserDetailsService _archivedUserDetailsService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        /// <param name="accountService">Service for interaction with <see cref="Account"/> entities.</param>
        /// <param name="membershipService">Service for interaction with accounts in Extranet and SharePoint.</param>
        /// <param name="userService">Service for interaction with <see cref="User"/> entities.</param>
        /// <param name="deleteUserRequestValidator">Validator to validate whether a <see cref="User"/> can be deleted or not.</param>
        /// <param name="permissionChecker">Permission checker to check for user permissions.</param>
        /// <param name="notificationService">Service for interaction with <see cref="Notification"/> entities.</param>
        /// <param name="documentCollaborationService">Service for interaction with <see cref="DocumentCollaboration"/> entities.</param>
        /// <param name="groupService">Service for interaction with <see cref="Group"/> entities.</param>
        /// <param name="calendarService">Service for interaction with <see cref="ICalendarEvent"/> entities.</param>
        /// <param name="meetingService">Service for interaction with <see cref="Meeting"/> entities.</param>
        /// <param name="meetingAttendeeService">Service for interaction with <see cref="Meeting.Attendees"/> entities.</param>
        /// <param name="globalRoleRequestBuilder">Builder for building a <see cref="DeleteUserGlobalRoleRequest"/>.</param>
        /// <param name="documentOriginatorRequestBuilder">Builder for building a <see cref="DeleteUserDocumentOriginatorRequest"/>.</param>
        /// <param name="headOfBranchRequestBuilder">Builder for building a <see cref="DeleteUserHeadOfBranchRequest"/>.</param>
        /// <param name="lastGroupManagerRequestBuilder">Builder for building a <see cref="DeleteUserLastGroupManagerRequest"/>.</param>
        /// <param name="lastHeadOfDelegationRequestBuilder">Builder for building a <see cref="DeleteUserLastHeadOfDelegationRequest"/>.</param>
        /// <param name="documentCheckedOutRequestBuilder">Builder for building a <see cref="DeleteUserDocumentCheckedOutRequest"/>.</param>
        /// <param name="meetingAttendeeRequestBuilder">Builder for building a <see cref="DeleteUserMeetingAttendeeRequest"/>.</param>
        /// <param name="archivedUserDetailsService">Service for interaction with <see cref="ArchivedUserDetails"/> entities.</param>
        /// <param name="collaborationOriginatorRequestBuilder">Builder for buiding a <see cref="DeleteUserCollaborationOriginatorRequest"/>.</param>
        public DeleteUserService(
            UnitOfWork unitOfWork,
            IImsDocumentService imsDocumentService,
            IAccountService accountService,
            IMembershipService membershipService,
            IUserService userService,
            IDeleteUserRequestValidator deleteUserRequestValidator,
            IPermissionChecker permissionChecker,
            INotificationService notificationService,
            IDocumentCollaborationService documentCollaborationService,
            IGroupService groupService,
            ICalendarService calendarService,
            IMeetingService meetingService,
            IMeetingAttendeeService meetingAttendeeService,
            IArchivedUserDetailsService archivedUserDetailsService,
            IDeleteUserGlobalRoleRequestBuilder globalRoleRequestBuilder,
            IDeleteUserDocumentOriginatorRequestBuilder documentOriginatorRequestBuilder,
            IDeleteUserHeadOfBranchRequestBuilder headOfBranchRequestBuilder,
            IDeleteUserLastGroupManagerRequestBuilder lastGroupManagerRequestBuilder,
            IDeleteUserLastHeadOfDelegationRequestBuilder lastHeadOfDelegationRequestBuilder,
            IDeleteUserDocumentCheckedOutRequestBuilder documentCheckedOutRequestBuilder,
            IDeleteUserMeetingAttendeeRequestBuilder meetingAttendeeRequestBuilder,
            IDeleteUserCollaborationOriginatorRequestBuilder collaborationOriginatorRequestBuilder)
        {
            _unitOfWork = unitOfWork
                ?? throw new ArgumentNullException(nameof(unitOfWork), "Cnanot be null");
            _imsDocumentService = imsDocumentService
                ?? throw new ArgumentNullException(nameof(imsDocumentService), "Cannot be null");
            _accountService = accountService
                ?? throw new ArgumentNullException(nameof(accountService), "Cannot be null");
            _membershipService = membershipService
                ?? throw new ArgumentNullException(nameof(membershipService), "Cannot be null");
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService), "Cannot be null");
            _deleteUserRequestValidator = deleteUserRequestValidator
                ?? throw new ArgumentNullException(nameof(deleteUserRequestValidator), "Cannot be null");
            _permissionChecker = permissionChecker
                ?? throw new ArgumentNullException(nameof(permissionChecker), "Cannot be null");
            _notificationService = notificationService
                ?? throw new ArgumentNullException(nameof(notificationService), "Cannot be null");
            _documentCollaborationService = documentCollaborationService
                ?? throw new ArgumentNullException(nameof(documentCollaborationService), "Cannot be null");
            _groupService = groupService
                ?? throw new ArgumentNullException(nameof(groupService), "Cannot be null");
            _calendarService = calendarService
                ?? throw new ArgumentNullException(nameof(calendarService), "Cannot be null");
            _meetingService = meetingService
                ?? throw new ArgumentNullException(nameof(meetingService), "Cannot be null");
            _meetingAttendeeService = meetingAttendeeService
                ?? throw new ArgumentNullException(nameof(meetingAttendeeService), "Cannot be null");
            _archivedUserDetailsService = archivedUserDetailsService
                ?? throw new ArgumentNullException(nameof(archivedUserDetailsService), "Cannot be null");
            _globalRoleRequestBuilder = globalRoleRequestBuilder
                ?? throw new ArgumentNullException(nameof(globalRoleRequestBuilder), "Cannot be null");
            _documentOriginatorRequestBuilder = documentOriginatorRequestBuilder
                ?? throw new ArgumentNullException(nameof(documentOriginatorRequestBuilder), "Cannot be null");
            _headOfBranchRequestBuilder = headOfBranchRequestBuilder
                ?? throw new ArgumentNullException(nameof(headOfBranchRequestBuilder), "Cannot be null");
            _lastGroupManagerRequestBuilder = lastGroupManagerRequestBuilder
                ?? throw new ArgumentNullException(nameof(lastGroupManagerRequestBuilder), "Cannot be null");
            _lastHeadOfDelegationRequestBuilder = lastHeadOfDelegationRequestBuilder
                ?? throw new ArgumentNullException(nameof(lastHeadOfDelegationRequestBuilder), "Cannot be null");
            _documentCheckedOutRequestBuilder = documentCheckedOutRequestBuilder
                ?? throw new ArgumentNullException(nameof(documentCheckedOutRequestBuilder), "Cannot be null");
            _meetingAttendeeRequestBuilder = meetingAttendeeRequestBuilder
                ?? throw new ArgumentNullException(nameof(meetingAttendeeRequestBuilder), "Cannot be null");
            _collaborationOriginatorRequestBuilder = collaborationOriginatorRequestBuilder
                ?? throw new ArgumentNullException(nameof(collaborationOriginatorRequestBuilder), "Cannot be null");
        }

        /// <summary>
        /// Method for getting the <see cref="DeleteUserGlobalRoleRequest"/> for the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="DeleteUserGlobalRoleRequest"/> for.</param>
        /// <returns>A built <see cref="DeleteUserGlobalRoleRequest"/>.</returns>
        public DeleteUserGlobalRoleRequest GetGlobalRoleRequest(User user)
        {
            user.EnsureNotNull(nameof(user));
            return _globalRoleRequestBuilder
                .SetUser(user)
                .Build();
        }

        /// <summary>
        /// Method for getting the <see cref="DeleteUserDocumentOriginatorRequest"/> for the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="DeleteUserDocumentOriginatorRequest"/> for.</param>
        /// <returns>A built <see cref="DeleteUserDocumentOriginatorRequest"/>.</returns>
        public DeleteUserDocumentOriginatorRequest GetDocumentOriginatorRequest(User user)
        {
            user.EnsureNotNull(nameof(user));
            return _documentOriginatorRequestBuilder
                .SetUser(user)
                .Build();
        }

        /// <summary>
        /// Method for getting the <see cref="DeleteUserHeadOfBranchRequest"/> for the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="DeleteUserHeadOfBranchRequest"/> for.</param>
        /// <returns>A built <see cref="DeleteUserHeadOfBranchRequest"/>.</returns>
        public DeleteUserHeadOfBranchRequest GetHeadOfBranchRequest(User user)
        {
            user.EnsureNotNull(nameof(user));
            return _headOfBranchRequestBuilder
                .SetUser(user)
                .Build();
        }

        /// <summary>
        /// Method for getting the <see cref="DeleteUserLastGroupManagerRequest"/> for the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="DeleteUserLastGroupManagerRequest"/> for.</param>
        /// <returns>A built <see cref="DeleteUserLastGroupManagerRequest"/>.</returns>
        public DeleteUserLastGroupManagerRequest GetLastGroupManagerRequest(User user)
        {
            user.EnsureNotNull(nameof(user));
            return _lastGroupManagerRequestBuilder
                .SetUser(user)
                .Build();
        }

        /// <summary>
        /// Method for getting the <see cref="DeleteUserLastHeadOfDelegationRequest"/> for the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="DeleteUserLastHeadOfDelegationRequest"/> for.</param>
        /// <returns>A built <see cref="DeleteUserLastHeadOfDelegationRequest"/>.</returns>
        public DeleteUserLastHeadOfDelegationRequest GetLastHeadOfDelegationRequest(User user)
        {
            user.EnsureNotNull(nameof(user));
            return _lastHeadOfDelegationRequestBuilder
                .SetUser(user)
                .Build();
        }

        /// <summary>
        /// Method for getting the <see cref="DeleteUserDocumentCheckedOutRequest"/> for the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="DeleteUserDocumentCheckedOutRequest"/> for.</param>
        /// <returns>A built <see cref="DeleteUserDocumentCheckedOutRequest"/>.</returns>
        public DeleteUserDocumentCheckedOutRequest GetDocumentCheckedOutRequest(User user)
        {
            user.EnsureNotNull(nameof(user));
            return _documentCheckedOutRequestBuilder
                .SetUser(user)
                .Build();
        }

        /// <summary>
        /// Method for getting the <see cref="DeleteUserMeetingAttendeeRequest"/> for the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="DeleteUserMeetingAttendeeRequest"/> for.</param>
        /// <returns>A built <see cref="DeleteUserMeetingAttendeeRequest"/>.</returns>
        public DeleteUserMeetingAttendeeRequest GetMeetingAttendeeRequest(User user)
        {
            user.EnsureNotNull(nameof(user));
            return _meetingAttendeeRequestBuilder
                .SetUser(user)
                .Build();
        }

        /// <summary>
        /// Method for getting the <see cref="DeleteUserCollaborationOriginatorRequest"/> for the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="DeleteUserCollaborationOriginatorRequest"/> for.</param>
        /// <returns>A built <see cref="DeleteUserCollaborationOriginatorRequest"/>.</returns>
        public DeleteUserCollaborationOriginatorRequest GetCollaborationOriginatorRequest(User user)
        {
            user.EnsureNotNull(nameof(user));
            return _collaborationOriginatorRequestBuilder
                .SetUser(user)
                .Build();
        }

        /// <summary>
        /// Method for getting all the documents that the given user is the originator of.
        /// </summary>
        /// <param name="user">The user to get all the documents that they are the originator of.</param>
        /// <returns>All the documents that the given user is the originator of.</returns>
        public IEnumerable<ImsDocument> GetOriginatorUserDocuments(User user)
        {
            user.EnsureNotNull(nameof(user));
            return _imsDocumentService.GetOriginatorUserDocuments(user);
        }

        /// <summary>
        /// Method for getting all the eligible <see cref="User"/>s to be assigned as the new <see cref="DocumentCollaboration.OriginatorUser"/>.
        /// </summary>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> to assign a new <see cref="DocumentCollaboration.OriginatorUser"/>.</param>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>A list of eligible <see cref="User"/>s to be the new <see cref="DocumentCollaboration.OriginatorUser"/>.</returns>
        public IEnumerable<User> GetUsersForNewCollaborationOriginator(DocumentCollaboration collaboration, User user)
        {
            collaboration.EnsureNotNull(nameof(collaboration));
            user.EnsureNotNull(nameof(user));

            var eligibleUsers = _userService.GetAll()
                 .Where(usr => usr.Id != user.Id)
                 .ToList();
            return eligibleUsers;
        }

        /// <summary>
        /// Method for getting all the eligible <see cref="User"/>s to be assigned as the new <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        /// <param name="imsDocument">The <see cref="ImsDocument"/> to assign a new <see cref="ImsDocument.OriginatingUser"/> to.</param>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>A list of eligible <see cref="User"/>s to be the new <see cref="ImsDocument.OriginatingUser"/>.</returns>
        public List<User> GetUsersForNewDocumentOriginator(ImsDocument imsDocument, User user)
        {
            imsDocument.EnsureNotNull(nameof(imsDocument));
            user.EnsureNotNull(nameof(user));

            var returnResult = new List<User>();
            var eligibleUsers = _userService.GetAll()
                .ToList()
                .Where(usr =>
                    usr.Id != user.Id &&
                    usr.GetUserOwner().Id == imsDocument.Originator.Id);

            if (RoleHasDocumentPermission(PermissionRole.Administrator))
            {
                returnResult.AddRange(eligibleUsers
                    .Where(usr => usr.Accounts.Any(account => account.Role == AccountRole.Administrator &&
                    account.Status == AccountStatus.Activated)));
            }

            if (RoleHasDocumentPermission(PermissionRole.GroupManager))
            {
                returnResult.AddRange(eligibleUsers
                    .Where(usr => usr.Accounts.Any(account => account.Role == AccountRole.GroupManager &&
                    account.Status == AccountStatus.Activated)));
            }

            if (RoleHasDocumentPermission(PermissionRole.HeadOfDelegation))
            {
                returnResult.AddRange(eligibleUsers
                    .Where(usr => usr.Accounts.Any(account => account.Role == AccountRole.HeadOfDelegation &&
                    account.Status == AccountStatus.Activated)));
            }

            if (RoleHasDocumentPermission(PermissionRole.User))
            {
                returnResult.AddRange(eligibleUsers
                    .Where(usr => usr.Accounts.Any(account => account.Role == AccountRole.User &&
                    account.Status == AccountStatus.Activated)));
            }

            return returnResult;
        }

        /// <summary>
        /// Method for assigning a new document originator user.
        /// </summary>
        /// <param name="imsDocument">The document to assign a new originator user for.</param>
        /// <param name="user">The user to assign to the document as the new originator user.</param>
        public void AssignNewDocumentOriginatorUser(ImsDocument imsDocument, User user)
        {
            imsDocument.EnsureNotNull(nameof(imsDocument));
            user.EnsureNotNull(nameof(user));

            ValidateNewUserAssigned(imsDocument, user);
            if (_documentCollaborationService.HasCollaboration(imsDocument))
            {
                var collaboration = _documentCollaborationService.GetAll()
                    .Single(collab => collab.Revision.Document.Id == imsDocument.Id);
                collaboration.OriginatorUser = user;
                _documentCollaborationService.Save(collaboration);
            }

            UpdateImsReviewWorkflows(imsDocument.OriginatingUser, user);
            imsDocument.OriginatingUser = user;
            _imsDocumentService.Save(imsDocument);
            NotifyNewDocumentOriginator(user, imsDocument);
        }

        /// <summary>
        /// Method for assigning a new <see cref="DocumentCollaboration.OriginatorUser"/>.
        /// </summary>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> to reassign the <see cref="DocumentCollaboration.OriginatorUser"/> for.</param>
        /// <param name="user">The <see cref="User"/> to reassign the <see cref="DocumentCollaboration.OriginatorUser"/> for.</param>
        public void AssignNewCollaborationOriginatorUser(DocumentCollaboration collaboration, User user)
        {
            collaboration.EnsureNotNull(nameof(collaboration));
            user.EnsureNotNull(nameof(user));
            collaboration.OriginatorUser = user;
            _documentCollaborationService.Save(collaboration);
            NotifyNewCollaborationOriginator(collaboration, user);
        }

        /// <summary>
        /// Method for deleting a <see cref="User"/>.
        /// </summary>
        /// <param name="userToDelete">The <see cref="User"/> to delete.</param>
        public void DeleteUser(User userToDelete)
        {
            userToDelete.EnsureNotNull(nameof(userToDelete));
            DeleteCalendarEventsForAuthor(userToDelete);
            RemoveUserFromMeetingAttendeeLists(userToDelete);
            _archivedUserDetailsService.StoreArchivedUserDetails(userToDelete);
            _membershipService.DeleteUser(userToDelete.Email);
            userToDelete.SetArchivedEmail();
            _accountService.DeleteAll(userToDelete);
            _userService.Archive(userToDelete);
        }

        /// <summary>
        /// Method for checking to see if a user can be deleted (I.E. all actions have been resolved).
        /// </summary>
        /// <param name="user">The user to check.</param>
        /// <returns>True if the user can be deleted.</returns>
        public bool CanUserBeDeleted(User user)
        {
            return _deleteUserRequestValidator.CanUserBeDeleted(user);
        }

        /// <summary>
        /// Method for assigning new group's <see cref="AccountRole.GroupManager"/>.
        /// </summary>
        /// <param name="group">Group to assign new <see cref="AccountRole.GroupManager"/> for.</param>
        /// <param name="oldManagerUser">The <see cref="User"/> with the <see cref="AccountRole.GroupManager"/> to be reassigned.</param>
        /// <param name="newManagerUser">The new user to be assigned as <see cref="AccountRole.GroupManager"/>.</param>
        public void AssignNewGroupManagerUser(Group group, User oldManagerUser, User newManagerUser)
        {
            if (group == null)
            {
                throw new ArgumentNullException(nameof(group), "Cannot be null");
            }

            var oldManagerAccount = group.Accounts
                .FirstOrDefault(a => a.User.Id == oldManagerUser.Id);
            var newManagerExistingAccountInGroup = group.Accounts.SingleOrDefault(a => a.User.Id == newManagerUser.Id);
            if (newManagerExistingAccountInGroup != null)
            {
                AssignNewRoleForExistingAccount(newManagerExistingAccountInGroup, AccountRole.GroupManager);
                _accountService.Save(newManagerExistingAccountInGroup);
            }
            else
            {
                var newAccount = CreateNewGroupManagerAccount(newManagerUser, group);
                _accountService.Save(newAccount);
            }

            NotifyNewGroupManager(newManagerUser, group);
            _accountService.Delete(oldManagerAccount);
        }

        /// <summary>
        /// Method for assigning a new group's head of delegation.
        /// </summary>
        /// <param name="group">The group to assign a new head of delegation for.</param>
        /// <param name="oldHeadOfDelegationUser">Old <see cref="User"/> with.</param>
        /// <param name="newHeadOfDelegationUser">New group's head of delegation user.</param>
        public void AssignNewHeadOfDelegationUser(Group group, User oldHeadOfDelegationUser, User newHeadOfDelegationUser)
        {
            if (group == null)
            {
                throw new ArgumentNullException(nameof(group), "Cannot be null");
            }

            var oldHoDAccount = group.Accounts
                .FirstOrDefault(a => a.User.Id == oldHeadOfDelegationUser.Id);

            var newHoDExistingAccountInGroup = group.Accounts.SingleOrDefault(a => a.User.Id == newHeadOfDelegationUser.Id);
            if (newHoDExistingAccountInGroup != null)
            {
                AssignNewRoleForExistingAccount(newHoDExistingAccountInGroup, AccountRole.HeadOfDelegation);
                _accountService.Save(newHoDExistingAccountInGroup);
            }
            else
            {
                var newAccount = CreateNewHeadOfDelegationAccount(newHeadOfDelegationUser, group);
                _accountService.Save(newAccount);
            }

            NotifyNewHeadOfDelegation(newHeadOfDelegationUser, group);
            _accountService.Delete(oldHoDAccount);
        }

        /// <summary>
        /// Validates that the new <see cref="User"/> being assigned meets the criteria to be assigned to the <see cref="ImsDocument"/>.
        /// </summary>
        /// <param name="imsDocument">The <see cref="ImsDocument"/> that the new <see cref="User"/> is being assigned to.</param>
        /// <param name="user">The <see cref="User"/> being assigned to the <see cref="ImsDocument"/>.</param>
        private void ValidateNewUserAssigned(ImsDocument imsDocument, User user)
        {
            var eligibleUsers = GetUsersForNewDocumentOriginator(imsDocument, imsDocument.OriginatingUser);

            if (eligibleUsers.Contains(user) == false)
            {
                throw new InvalidUserAssignedException("The user is not valid to be the new document originator", nameof(user));
            }
        }

        /// <summary>
        /// Method for checking to see if the given <see cref="PermissionRole"/> has the correct permissions to be the new <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        /// <param name="role">The <see cref="PermissionRole"/> to check the permissions for.</param>
        /// <returns>True if the <see cref="PermissionRole"/> has <see cref="Permission"/>.</returns>
        private bool RoleHasDocumentPermission(PermissionRole role)
        {
            var permissionsToValidate = new List<bool>()
            {
                _permissionChecker.RoleHasPermission(role, Permission.CheckOutInDgwmDraft),
                _permissionChecker.RoleHasPermission(role, Permission.CreateDgwmDocument),
                _permissionChecker.RoleHasPermission(role, Permission.NewDgwmDocumentRevision),
                _permissionChecker.RoleHasPermission(role, Permission.ViewDgwmDraft),
                _permissionChecker.RoleHasPermission(role, Permission.ViewPublishedDgwmDocumentMetadata),
                _permissionChecker.RoleHasPermission(role, Permission.ViewPublishedDgwmDocumentRevision)
            };

            return permissionsToValidate.TrueForAll(perm => perm);
        }

        /// <summary>
        /// Notifies the new document originator that they are the new document originator.
        /// </summary>
        /// <param name="user">The user to notify.</param>
        /// <param name="document">The document that the new user has been assigned to.</param>
        private void NotifyNewDocumentOriginator(User user, ImsDocument document)
        {
            _notificationService.SendNotification(
                user,
                document.Group,
                Notification.Categories.Action,
                $"You have been assigned to the document: {document.DocumentNumber}, as the new originator",
                "Documents",
                "Document",
                document.Id);
        }

        /// <summary>
        /// Notifies the new <see cref="DocumentCollaboration.OriginatorUser"/> that they are the new <see cref="DocumentCollaboration.OriginatorUser"/>.
        /// </summary>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> that the <see cref="User"/> has been assigned as new <see cref="DocumentCollaboration.OriginatorUser"/>.</param>
        /// <param name="user">The <see cref="User"/> to notify.</param>
        private void NotifyNewCollaborationOriginator(DocumentCollaboration collaboration, User user)
        {
            _notificationService.SendNotification(
                user,
                collaboration.Revision.Document.Group,
                Notification.Categories.Action,
                $"You have been assigned to be the new originator of the collaboration on document: {collaboration.Revision.Document.DocumentName} (Revision: {collaboration.Revision.RevisionNumber})",
                "Documents",
                "Document",
                collaboration.Revision.Document.Id);
        }

        /// <summary>
        /// Creates new account with group manager role for the <see cref="Group"/> and the <see cref="User"/>.
        /// </summary>
        /// <param name="newGroupManager">User to add account to.</param>
        /// <param name="group">Group to add account to.</param>
        /// <returns>New account with group manager role.</returns>
        private Account CreateNewGroupManagerAccount(User newGroupManager, Group group)
        {
            var account = new Account()
            {
                Group = group,
                Role = AccountRole.GroupManager,
                Approved = true,
                RequestReason = "User was assigned Group Manager role when last Group Manager had been deleted.",
                ReceiveEmailActionNotifications = true,
                ReceiveEmailInformationNotifications = true,
                Status = AccountStatus.Activated,
                User = newGroupManager
            };
            return account;
        }

        /// <summary>
        /// Method for assigning new <see cref="AccountRole"/> to given <see cref="Account"/>.
        /// </summary>
        /// <param name="account"><see cref="Account"/> to reassign the <see cref="AccountRole"/> for.</param>
        /// <param name="role"><see cref="AccountRole"/> to be reassigned.</param>
        private void AssignNewRoleForExistingAccount(Account account, AccountRole role)
        {
            account.Role = role;
            account.Status = AccountStatus.Activated;
            account.Approved = true;
            account.ReceiveEmailActionNotifications = true;
            account.ReceiveEmailInformationNotifications = true;
        }

        /// <summary>
        /// Creates new <see cref="Account"/> with <see cref="AccountRole.HeadOfDelegation"/> for the <see cref="Group"/> and the <see cref="User"/>.
        /// </summary>
        /// <param name="newHoDUser">User to add account to.</param>
        /// <param name="group">Group to add account to.</param>
        /// <returns>New account with <see cref="AccountRole.HeadOfDelegation"/>.</returns>
        private Account CreateNewHeadOfDelegationAccount(User newHoDUser, Group group)
        {
            var account = new Account()
            {
                Group = group,
                Role = AccountRole.HeadOfDelegation,
                Approved = true,
                RequestReason = "User was assigned Head of Delegation role when last Head of Delegation had been deleted.",
                ReceiveEmailActionNotifications = true,
                ReceiveEmailInformationNotifications = true,
                Status = AccountStatus.Activated,
                User = newHoDUser
            };
            return account;
        }

        /// <summary>
        /// Notifies the new group manager that they are the new group manager for a given group.
        /// </summary>
        /// <param name="user">The user to notify.</param>
        /// <param name="group">The group that the new user has been assigned to.</param>
        private void NotifyNewGroupManager(User user, Group group)
        {
            _notificationService.SendNotification(
                user,
                group,
                Notification.Categories.Action,
                $"You have been assigned Group Manager role for the group: {group.FullName}",
                "Group",
                "Index",
                group.Id);
        }

        /// <summary>
        /// Notifies the new head of delegation that they are the new head of delegation for a given group.
        /// </summary>
        /// <param name="user">The user to notify.</param>
        /// <param name="group">The group that the new user has been assigned to.</param>
        private void NotifyNewHeadOfDelegation(User user, Group group)
        {
            _notificationService.SendNotification(
                user,
                group,
                Notification.Categories.Action,
                $"You have been assigned Head of Delegation role for the group: {group.FullName}",
                "Group",
                "Index",
                group.Id);
        }

        /// <summary>
        /// Deletes <see cref="ICalendarEvent"/>s that the <see cref="User"/> is the author of.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to remove the <see cref="ICalendarEvent"/>s for.</param>
        private void DeleteCalendarEventsForAuthor(User user)
        {
            var calendarEventsToDelete = GetCalendarEventsForAuthor(user);
            foreach (var calendarEvent in calendarEventsToDelete)
            {
                _calendarService.DeleteCalendarEvent(calendarEvent, user);
            }
        }

        /// <summary>
        /// Gets <see cref="ICalendarEvent"/>s that the <see cref="User"/> is the author of.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="ICalendarEvent"/>s for.</param>
        /// <returns>The <see cref="ICalendarEvent"/>s that the <see cref="User"/> is the author of.</returns>
        private IEnumerable<ICalendarEvent> GetCalendarEventsForAuthor(User user)
        {
            var calendarEvents = _calendarService.GetCalendarEventsForAuthor(user, DateTime.Now, DateTime.MaxValue);
            return calendarEvents;
        }

        /// <summary>
        /// Method for removing <see cref="User"/> from all active <see cref="Meeting.Attendees"/> lists he is currently on.
        /// </summary>
        /// <param name="user"><see cref="User"/> to be removed from all active <see cref="Meeting.Attendees"/> lists.</param>
        private void RemoveUserFromMeetingAttendeeLists(User user)
        {
            var meetingsToRemoveUserFromAttendeeList = _meetingService.GetActiveMeetingsWhereUserIsAttendee(user);
            foreach (var meeting in meetingsToRemoveUserFromAttendeeList)
            {
                var attendee = _meetingAttendeeService.GetAttendee(user, meeting);
                _meetingAttendeeService.Delete(attendee.Id);
            }
        }

        /// <summary>
        /// Method to find and update all the <see cref="DgwmWorkflow"/>(s) where the <see cref="User"/> being deleted is a reviewer.
        /// </summary>
        /// <param name="userBeingDeleted">The <see cref="User"/> being deleted.</param>
        /// <param name="reassignedUser">The <see cref="User"/> to reassign as the reviewer.</param>
        private void UpdateImsReviewWorkflows(User userBeingDeleted, User reassignedUser)
        {
            var reviewLines = _unitOfWork.GetRepository<DgwmWorkflowReviewLine>()
                .UnderlyingDbSet()
                .Where(line =>
                    line.Reviewer.Id == userBeingDeleted.Id)
                .ToList();

            if (reviewLines.Any())
            {
                foreach (var reviewLine in reviewLines)
                {
                    reviewLine.Reviewer = reassignedUser;
                    _unitOfWork.GetRepository<DgwmWorkflowReviewLine>().Save(reviewLine);
                }
            }
        }
    }
}
