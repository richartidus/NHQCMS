using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for deleting a <see cref="User"/>.
    /// </summary>
    [RequireSuperUser]
    public class DeleteUserController : CmsController
    {
        /// <summary>
        /// Service for interaction with <see cref="User"/> entities.
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// Service for interaction with <see cref="Group"/> entities.
        /// </summary>
        private readonly IGroupService _groupService;

        /// <summary>
        /// Builder for building a <see cref="AssignNewUserViewModel"/> to assign a <see cref="User"/> to a <see cref="CmsGlobalRole"/>.
        /// </summary>
        private readonly IAssignNewGlobalRoleHolderViewModelBuilder _assignNewGlobalRoleUserViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="AssignNewUserViewModel"/> to assign a <see cref="User"/> as the <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        private readonly IAssignNewDocumentOriginatorViewModelBuilder _assignNewDocumentOriginatorUserViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="AssignNewUserViewModel"/> to assign a <see cref="User"/> as the <see cref="Branch.BranchHead"/>.
        /// </summary>
        private readonly IAssignNewHeadOfBranchViewModelBuilder _assignNewHeadOfBranchViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="AssignNewUserViewModel"/> to assign new <see cref="AccountRole.GroupManager"/>.
        /// </summary>
        private readonly IAssignNewGroupManagerViewModelBuilder _assignNewGroupManagerViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="AssignNewUserViewModel"/> to assign new <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        private readonly IAssignNewHeadOfDelegationViewModelBuilder _assignNewHeadOfDelegationViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="AssignNewUserViewModel"/> to assign new <see cref="DocumentCollaboration.OriginatorUser"/>.
        /// </summary>
        private readonly IAssignNewOriginatorOfCollaborationViewModelBuilder _assignNewOriginatorOfCollaborationViewModelBuilder;

        /// <summary>
        /// Service for interaction with <see cref="CmsGlobalRole"/> entities.
        /// </summary>
        private readonly ICmsGlobalRoleService _cmsGlobalRoleService;

        /// <summary>
        /// Service for interaction with <see cref="ImsDocument"/> entities.
        /// </summary>
        private readonly IImsDocumentService _imsDocumentService;

        /// <summary>
        /// Service for deleting a <see cref="User"/>.
        /// </summary>
        private readonly IDeleteUserService _deleteUserService;

        /// <summary>
        /// Service for interaction with <see cref="Branch"/> entities.
        /// </summary>
        private readonly IBranchService _branchService;

        /// <summary>
        /// Service for interaction with <see cref="Document.Revisions"/> in the sharepoint.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Service for interaction with <see cref="Document"/> entities.
        /// </summary>
        private readonly IDocumentService _documentService;

        /// <summary>
        /// Service for interaction with <see cref="DocumentCollaboration"/> entities.
        /// </summary>
        private readonly IDocumentCollaborationService _collaborationService;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserGlobalRoleHolderViewModel"/>.
        /// </summary>
        private readonly IDeleteUserGlobalRoleHolderViewModelBuilder _globalRoleHolderViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserDocumentOriginatorViewModel"/>.
        /// </summary>
        private readonly IDeleteUserDocumentOriginatorViewModelBuilder _documentOriginatorViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserHeadOfBranchViewModel"/>.
        /// </summary>
        private readonly IDeleteUserHeadOfBranchViewModelBuilder _headOfBranchViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserLastGroupManagerViewModel"/>.
        /// </summary>
        private readonly IDeleteUserLastGroupManagerViewModelBuilder _lastGroupManagerViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserLastHeadOfDelegationViewModel"/>.
        /// </summary>
        private readonly IDeleteUserLastHeadOfDelegationViewModelBuilder _lastHeadOfDelegationViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserDocumentCheckedOutViewModel"/>.
        /// </summary>
        private readonly IDeleteUserDocumentCheckedOutViewModelBuilder _documentCheckedOutViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserMeetingAttendeeViewModel"/>.
        /// </summary>
        private readonly IDeleteUserMeetingAttendeeViewModelBuilder _meetingAttendeeViewModelBuilder;

        /// <summary>
        /// The validator to ensure that the <see cref="User"/> can be deleted.
        /// </summary>
        private readonly IDeleteUserRequestValidator _deleteUserValidator;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserChecksViewModel"/>.
        /// </summary>
        private readonly IDeleteUserChecksViewModelBuilder _deleteUserChecksViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserOriginatorOfCollaborationViewModel"/>.
        /// </summary>
        private readonly IDeleteUserOriginatorOfCollaborationViewModelBuilder _originatorOfCollaborationViewModelBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        /// <param name="userService">Service for interaction with <see cref="User"/> entities.</param>
        /// <param name="groupService">Service for interaction with <see cref="Group"/> entities.</param>
        /// <param name="cmsGlobalRoleService">Service for interaction with <see cref="CmsGlobalRole"/> entities.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        /// <param name="assignNewGlobalRoleHolderViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new <see cref="CmsGlobalRole"/>.</param>
        /// <param name="assignNewDocumentOriginatorViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new <see cref="ImsDocument.OriginatingUser"/>.</param>
        /// <param name="assignNewHeadOfBranchViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new <see cref="Branch.BranchHead"/>.</param>
        /// <param name="assignNewGroupManagerViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new <see cref="AccountRole.GroupManager"/>.</param>
        /// <param name="assignNewHeadOfDelegationViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new <see cref="AccountRole.HeadOfDelegation"/>.</param>
        /// <param name="assignNewOriginatorOfCollaborationViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new <see cref="DocumentCollaboration.OriginatorUser"/>.</param>
        /// <param name="branchService">Service for interaction with <see cref="Branch"/> entitites.</param>
        /// <param name="deleteUserService">Service for deleting a <see cref="User"/>.</param>
        /// <param name="documentRevisionService">Service for interaction with <see cref="Document.Revisions"/> in the sharepoint.</param>
        /// <param name="documentService">Service for interaction with <see cref="Document"/> entities.</param>
        /// <param name="documentCollaborationService">Service for interaction with <see cref="DocumentCollaboration"/> entities.</param>
        /// <param name="globalRoleHolderViewModelBuilder">Builder for building a <see cref="DeleteUserGlobalRoleHolderViewModel"/>.</param>
        /// <param name="documentOriginatorViewModelBuilder">Builder for building a <see cref="DeleteUserDocumentOriginatorViewModel"/>.</param>
        /// <param name="headOfBranchViewModelBuilder">Builder for building a <see cref="DeleteUserHeadOfBranchViewModel"/>.</param>
        /// <param name="lastGroupManagerViewModelBuilder">Builder for building a <see cref="DeleteUserLastGroupManagerViewModel"/>.</param>
        /// <param name="lastHeadOfDelegationViewModelBuilder">Builder for building a <see cref="DeleteUserLastHeadOfDelegationViewModel"/>.</param>
        /// <param name="documentCheckedOutViewModelBuilder">Builder for building a <see cref="DeleteUserDocumentCheckedOutViewModel"/>.</param>
        /// <param name="meetingAttendeeViewModelBuilder">Builder for building a <see cref="DeleteUserMeetingAttendeeViewModel"/>.</param>
        /// <param name="deleteUserValidator">The validator to ensure that the <see cref="User"/> can be deleted.</param>
        /// <param name="deleteUserChecksViewModelBuilder">Builder for building a <see cref="DeleteUserChecksViewModel"/>.</param>
        /// <param name="originatorOfCollaborationViewModelBuilder">Builder for building a <see cref="DeleteUserOriginatorOfCollaborationViewModel"/>.</param>
        public DeleteUserController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IUserService userService,
            IGroupService groupService,
            ICmsGlobalRoleService cmsGlobalRoleService,
            IImsDocumentService imsDocumentService,
            IAssignNewGlobalRoleHolderViewModelBuilder assignNewGlobalRoleHolderViewModelBuilder,
            IAssignNewDocumentOriginatorViewModelBuilder assignNewDocumentOriginatorViewModelBuilder,
            IAssignNewHeadOfBranchViewModelBuilder assignNewHeadOfBranchViewModelBuilder,
            IAssignNewGroupManagerViewModelBuilder assignNewGroupManagerViewModelBuilder,
            IAssignNewHeadOfDelegationViewModelBuilder assignNewHeadOfDelegationViewModelBuilder,
            IAssignNewOriginatorOfCollaborationViewModelBuilder assignNewOriginatorOfCollaborationViewModelBuilder,
            IBranchService branchService,
            IDeleteUserService deleteUserService,
            IDocumentRevisionService documentRevisionService,
            IDocumentService documentService,
            IDocumentCollaborationService documentCollaborationService,
            IDeleteUserGlobalRoleHolderViewModelBuilder globalRoleHolderViewModelBuilder,
            IDeleteUserDocumentOriginatorViewModelBuilder documentOriginatorViewModelBuilder,
            IDeleteUserHeadOfBranchViewModelBuilder headOfBranchViewModelBuilder,
            IDeleteUserLastGroupManagerViewModelBuilder lastGroupManagerViewModelBuilder,
            IDeleteUserLastHeadOfDelegationViewModelBuilder lastHeadOfDelegationViewModelBuilder,
            IDeleteUserDocumentCheckedOutViewModelBuilder documentCheckedOutViewModelBuilder,
            IDeleteUserMeetingAttendeeViewModelBuilder meetingAttendeeViewModelBuilder,
            IDeleteUserRequestValidator deleteUserValidator,
            IDeleteUserChecksViewModelBuilder deleteUserChecksViewModelBuilder,
            IDeleteUserOriginatorOfCollaborationViewModelBuilder originatorOfCollaborationViewModelBuilder)
            : base(logger, unitOfWork)
        {
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService), "Cannot be null");
            _groupService = groupService
                ?? throw new ArgumentNullException(nameof(groupService), "Cannot be null");
            _cmsGlobalRoleService = cmsGlobalRoleService
                ?? throw new ArgumentNullException(nameof(cmsGlobalRoleService), "Cannot be null");
            _imsDocumentService = imsDocumentService
                ?? throw new ArgumentNullException(nameof(imsDocumentService), "Cannot be null");
            _assignNewGlobalRoleUserViewModelBuilder = assignNewGlobalRoleHolderViewModelBuilder
                ?? throw new ArgumentNullException(nameof(assignNewGlobalRoleHolderViewModelBuilder), "Cannot be null");
            _assignNewDocumentOriginatorUserViewModelBuilder = assignNewDocumentOriginatorViewModelBuilder
                ?? throw new ArgumentNullException(nameof(assignNewDocumentOriginatorViewModelBuilder), "Cannot be null");
            _deleteUserService = deleteUserService
                ?? throw new ArgumentNullException(nameof(deleteUserService), "Cannot be null");
            _assignNewHeadOfDelegationViewModelBuilder = assignNewHeadOfDelegationViewModelBuilder
                ?? throw new ArgumentNullException(nameof(assignNewHeadOfDelegationViewModelBuilder), "Cannot be null");
            _branchService = branchService
                ?? throw new ArgumentNullException(nameof(branchService), "Cannot be null");
            _assignNewHeadOfBranchViewModelBuilder = assignNewHeadOfBranchViewModelBuilder
                ?? throw new ArgumentNullException(nameof(assignNewHeadOfBranchViewModelBuilder), "Cannot be null");
            _assignNewGroupManagerViewModelBuilder = assignNewGroupManagerViewModelBuilder
                ?? throw new ArgumentNullException(nameof(assignNewGroupManagerViewModelBuilder), "Cannot be null");
            _assignNewOriginatorOfCollaborationViewModelBuilder = assignNewOriginatorOfCollaborationViewModelBuilder
                ?? throw new ArgumentNullException(nameof(assignNewOriginatorOfCollaborationViewModelBuilder), "Cannot be null");
            _documentRevisionService = documentRevisionService
                ?? throw new ArgumentNullException(nameof(documentRevisionService), "Cannot be null");
            _documentService = documentService
                ?? throw new ArgumentNullException(nameof(documentService), "Cannot be null");
            _collaborationService = documentCollaborationService
                ?? throw new ArgumentNullException(nameof(documentCollaborationService), "Cannot be null");
            _globalRoleHolderViewModelBuilder = globalRoleHolderViewModelBuilder
                ?? throw new ArgumentNullException(nameof(globalRoleHolderViewModelBuilder), "Cannot be null");
            _documentOriginatorViewModelBuilder = documentOriginatorViewModelBuilder
                ?? throw new ArgumentNullException(nameof(documentOriginatorViewModelBuilder), "Cannot be null");
            _headOfBranchViewModelBuilder = headOfBranchViewModelBuilder
                ?? throw new ArgumentNullException(nameof(headOfBranchViewModelBuilder), "Cannot be null");
            _lastGroupManagerViewModelBuilder = lastGroupManagerViewModelBuilder
                ?? throw new ArgumentNullException(nameof(lastGroupManagerViewModelBuilder), "Cannot be null");
            _lastHeadOfDelegationViewModelBuilder = lastHeadOfDelegationViewModelBuilder
                ?? throw new ArgumentNullException(nameof(lastHeadOfDelegationViewModelBuilder), "Cannot be null");
            _documentCheckedOutViewModelBuilder = documentCheckedOutViewModelBuilder
                ?? throw new ArgumentNullException(nameof(documentCheckedOutViewModelBuilder), "Cannot be null");
            _meetingAttendeeViewModelBuilder = meetingAttendeeViewModelBuilder
                ?? throw new ArgumentNullException(nameof(meetingAttendeeViewModelBuilder), "Cannot be null");
            _deleteUserValidator = deleteUserValidator
                ?? throw new ArgumentNullException(nameof(deleteUserValidator), "Cannot be null");
            _deleteUserChecksViewModelBuilder = deleteUserChecksViewModelBuilder
                ?? throw new ArgumentNullException(nameof(deleteUserChecksViewModelBuilder), "Cannot be null");
            _originatorOfCollaborationViewModelBuilder = originatorOfCollaborationViewModelBuilder
                ?? throw new ArgumentNullException(nameof(originatorOfCollaborationViewModelBuilder), "Cannot be null");
        }

        /// <summary>
        /// Method for getting the _DeleteUserChecksModal.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> to delete.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult DeleteUserChecks(int userId)
        {
            var userToDelete = _userService.Get(userId);
            var meetingAttendeeDomainModel = _deleteUserService.GetMeetingAttendeeRequest(userToDelete);
            var viewModel = _deleteUserChecksViewModelBuilder
                .SetUser(userToDelete)
                .SetMeetingAttendeeDomainModel(meetingAttendeeDomainModel)
                .Build();

            return PartialView("~/Views/User/_DeleteUserChecksModal.cshtml", new DeleteUserChecksViewModel(userToDelete));
        }

        /// <summary>
        /// Method for getting the _GlobalRoleHolderPanel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The panel contents.</returns>
        [HttpGet]
        public ActionResult GetGlobalRolePanel(int userId)
        {
            var user = _userService.Get(userId);
            var domainModel = _deleteUserService.GetGlobalRoleRequest(user);
            var viewModel = _globalRoleHolderViewModelBuilder
                .SetUser(user)
                .SetDomainModel(domainModel)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_GlobalRolePanel.cshtml", viewModel);
        }

        /// <summary>
        /// Method for getting the _DocumentOriginatorPanel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The panel contents.</returns>
        [HttpGet]
        public ActionResult GetDocumentOriginatorPanel(int userId)
        {
            var user = _userService.Get(userId);
            var domainModel = _deleteUserService.GetDocumentOriginatorRequest(user);
            var viewModel = _documentOriginatorViewModelBuilder
                .SetUser(user)
                .SetDomainModel(domainModel)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_DocumentOriginatorPanel.cshtml", viewModel);
        }

        /// <summary>
        /// Method for getting the _HeadOfBranchPanel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The panel contents.</returns>
        [HttpGet]
        public ActionResult GetHeadOfBranchPanel(int userId)
        {
            var user = _userService.Get(userId);
            var domainModel = _deleteUserService.GetHeadOfBranchRequest(user);
            var viewModel = _headOfBranchViewModelBuilder
                .SetUser(user)
                .SetDomainModel(domainModel)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_HeadOfBranchPanel.cshtml", viewModel);
        }

        /// <summary>
        /// Method for getting the _LastGroupManagerPanel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The panel contents.</returns>
        [HttpGet]
        public ActionResult GetLastGroupManagerPanel(int userId)
        {
            var user = _userService.Get(userId);
            var domainModel = _deleteUserService.GetLastGroupManagerRequest(user);
            var viewModel = _lastGroupManagerViewModelBuilder
                .SetUser(user)
                .SetDomainModel(domainModel)
                .Build();

            return PartialView("~/Views/user/DeleteUserChecks/_LastGroupManagerPanel.cshtml", viewModel);
        }

        /// <summary>
        /// Method for getting the _LastHeadOfDelegationPanel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The panel contents.</returns>
        [HttpGet]
        public ActionResult GetLastHeadOfDelegationPanel(int userId)
        {
            var user = _userService.Get(userId);
            var domainModel = _deleteUserService.GetLastHeadOfDelegationRequest(user);
            var viewModel = _lastHeadOfDelegationViewModelBuilder
                .SetUser(user)
                .SetDomainModel(domainModel)
                .Build();

            return PartialView("~/Views/user/DeleteUserChecks/_LastHeadOfDelegationPanel.cshtml", viewModel);
        }

        /// <summary>
        /// Method for getting the _DocumentCheckedOutPanel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The panel contents.</returns>
        [HttpGet]
        public ActionResult GetDocumentCheckedOutPanel(int userId)
        {
            var user = _userService.Get(userId);
            var domainModel = _deleteUserService.GetDocumentCheckedOutRequest(user);
            var viewModel = _documentCheckedOutViewModelBuilder
                .SetUser(user)
                .SetDomainModel(domainModel)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_DocumentCheckedOutPanel.cshtml", viewModel);
        }

        /// <summary>
        /// Method for getting the originator of collaboration panel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The originator of collaboration panel.</returns>
        [HttpGet]
        public ActionResult GetOriginatorOfCollaborationPanel(int userId)
        {
            var user = _userService.Get(userId);
            var domainModel = _deleteUserService.GetOriginatorOfCollaborationRequest(user);
            var viewModel = _originatorOfCollaborationViewModelBuilder
                .SetUser(user)
                .SetDomainModel(domainModel)
                .Build();
            return PartialView("~/Views/User/DeleteUserChecks/_OriginatorOfCollaborationPanel.cshtml", viewModel);
        }

        /// <summary>
        /// Gets the confirm delete modal for deleting a <see cref="User"/>.
        /// Method for getting the _ForceDiscardModal to force a discard on a checked out <see cref="Document"/>.
        /// </summary>
        /// <param name="id">The Id of the <see cref="Document"/> that is having their check out discarded.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult ForceDiscardCheckOut(int id)
        {
            var returnResult = default(ActionResult);
            var document = UnitOfWork.GetRepository<Document>().Get(id);
            if (_documentRevisionService.DraftCheckedOut(document.GetLatestCreatedRevision()))
            {
                var viewModel = new DeleteUserDocumentCheckedOutItemViewModel(document)
                {
                    CheckedOutUserId = _documentRevisionService.DraftCheckedOutTo(document.GetLatestCreatedRevision()).Id
                };
                returnResult = PartialView("~/Views/User/DeleteUserChecks/_ForceDiscardModal.cshtml", viewModel);
            }
            else
            {
                Response.StatusCode = 400;
                returnResult = GetErrorAlertView("This document is not checked out");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for forcing a discard on a checked out <see cref="Document"/>.
        /// </summary>
        /// <param name="documentId">The Id of the <see cref="Document"/> to discard the check out for.</param>
        /// <param name="userId">The Id of the <see cref="User"/> that the <see cref="Document"/> is checked out.</param>
        /// <returns>The _DeleteUserChecksModal.</returns>
        [HttpGet]
        public ActionResult ForceCheckOutDocument(int documentId, int userId)
        {
            var returnResult = default(ActionResult);
            var document = _documentService.Get(documentId);
            if (_documentRevisionService.DraftCheckedOut(document.GetLatestCreatedRevision()))
            {
                _documentRevisionService.DraftCheckOutForceDiscard(document.GetLatestCreatedRevision());
                var userToDelete = _userService.Get(userId);
                returnResult = PartialView("~/Views/User/_DeleteUserChecksModal.cshtml", new DeleteUserChecksViewModel(userToDelete));
            }
            else
            {
                returnResult = GetErrorAlertView("Document is not checked out");
            }

            return returnResult;
        }

        /// <summary>
        /// Gets the _ConfirmDeleteUserModal for deleting a <see cref="User"/>.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> to delete.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult ConfirmDeleteUser(int userId)
        {
            var userToDelete = _userService.Get(userId);
            var viewModel = new DeleteUserViewModel(userToDelete);

            return PartialView("~/Views/User/_ConfirmDeleteUserModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for deleting a <see cref="User"/>.
        /// </summary>
        /// <param name="viewModel">The <see cref="DeleteUserViewModel"/> to get the <see cref="User"/> details from.</param>
        /// <returns>ActionResult.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult DeleteUser(DeleteUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            if (ModelState.IsValid)
            {
                var userToDelete = _userService.Get(viewModel.UserId.Value);
                if (userToDelete != GetCurrentUser() &&
                    _deleteUserService.CanUserBeDeleted(userToDelete))
                {
                    _deleteUserService.DeleteUser(userToDelete);
                    ProvideFeedback(MessageType.Success, "Successfully deleted user");
                }
                else if (_deleteUserService.CanUserBeDeleted(userToDelete) == false)
                {
                    Response.StatusCode = 400;
                    returnResult = GetErrorAlertView("User cannot be deleted until all actions have been resolved");
                }
                else if (userToDelete.Id == GetCurrentUser().Id)
                {
                    Response.StatusCode = 400;
                    returnResult = GetErrorAlertView("Unable to delete own user");
                }
            }
            else
            {
                Response.StatusCode = 400;
                returnResult = GetErrorAlertView($"Unable to delete {viewModel.UserName}.");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the _AssignNewGlobalRoleHolderPanel to assign a new <see cref="User"/>.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <param name="context">The context in which to reassign the <see cref="CmsGlobalRole"/> holder.</param>
        /// <returns>Modal contents.</returns>
        [HttpGet]
        public ActionResult AssignNewGlobalRoleUser(int userId, AssignNewUserContext context)
        {
            if (context.IsNewGlobalRole() == false)
            {
                throw new InvalidOperationException("The context must be a type of New CmsGlobalRole");
            }

            var user = _userService.Get(userId);
            var viewModel = _assignNewGlobalRoleUserViewModelBuilder
                .SetUserBeingDeleted(user)
                .SetBuildContext(context)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_AssignNewGlobalRoleHolderModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for assigning a new <see cref="User"/> to a <see cref="CmsGlobalRole"/>.
        /// </summary>
        /// <param name="viewModel">The <see cref="AssignNewUserViewModel"/> to get the new <see cref="User"/> details from.</param>
        /// <returns>_DeleteUserChecksModal.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult AssignNewGlobalRoleUser(AssignNewUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            var userToAssign = _userService.Get(viewModel.NewUserId.Value);

            if (ModelState.IsValid)
            {
                if (viewModel.Context.Value.IsNewGlobalRole())
                {
                    _cmsGlobalRoleService.AssignNewGlobalRole(userToAssign, viewModel.Context.Value.ToGlobalRole());
                }

                returnResult = DeleteUserChecks(viewModel.UserId.Value);
            }
            else
            {
                returnResult = GetErrorAlertView("Unable to assign new user");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting _AssignNewHeadOfBranchModal to assign a new <see cref="User"/> based on the context.
        /// </summary>
        /// <param name="branchId">The Id of the <see cref="Branch"/> to assign a new <see cref="Branch.BranchHead"/> for.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult AssignNewBranchHeadUser(int branchId)
        {
            var branch = _branchService.Get(branchId, true);
            var viewModel = _assignNewHeadOfBranchViewModelBuilder
                .SetUserBeingDeleted(branch.BranchHead)
                .SetBranch(branch)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_AssignNewHeadOfBranchModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for assigning a new <see cref="User"/> as a new <see cref="Branch.BranchHead"/>.
        /// </summary>
        /// <param name="viewModel">The <see cref="AssignNewUserViewModel"/> to get the new <see cref="User"/> details from.</param>
        /// <returns>_DeleteUserChecksModal.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult AssignNewHeadOfBranchUser(AssignNewUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            var userToAssign = _userService.Get(viewModel.NewUserId.Value);
            var branch = _branchService.Get(viewModel.ContextId);
            if (ModelState.IsValid)
            {
                branch.BranchHead = userToAssign;
                _branchService.Save(branch);
                returnResult = DeleteUserChecks(viewModel.UserId.Value);
            }
            else
            {
                returnResult = GetErrorAlertView("Unable to assign new user");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting _AssignNewGroupManagerModal to assign a new <see cref="User"/>.
        /// </summary>
        /// <param name="groupId">The Id of the <see cref="Group"/> to assign a new <see cref="AccountRole.GroupManager"/> for.</param>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult AssignNewGroupManagerUser(int groupId, int userId)
        {
            var group = _groupService.Get(groupId, true);
            var user = _userService.Get(userId, false);
            var viewModel = _assignNewGroupManagerViewModelBuilder
                .SetUserBeingDeleted(user)
                .SetGroup(group)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_AssignNewGroupManagerModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for assigning a new <see cref="User"/> as a new <see cref="AccountRole.GroupManager"/>.
        /// </summary>
        /// <param name="viewModel">The <see cref="AssignNewUserViewModel"/> to get the new <see cref="User"/> details from.</param>
        /// <returns>_DeleteUserChecksModal.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult AssignNewGroupManagerUser(AssignNewUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            if (ModelState.IsValid)
            {
                var oldManagerUser = _userService.Get(viewModel.UserId.Value);
                var newManagerUser = _userService.Get(viewModel.NewUserId.Value);
                var group = _groupService.Get(viewModel.ContextId, true);
                _deleteUserService.AssignNewGroupManagerUser(group, oldManagerUser, newManagerUser);
                returnResult = DeleteUserChecks(viewModel.UserId.Value);
            }
            else
            {
                returnResult = GetErrorAlertView("Unable to assign new user.");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting _AssignNewHeadOfDelegationModal to assign a new <see cref="User"/>.
        /// </summary>
        /// <param name="groupId">The Id of the <see cref="Group"/> to assign a new <see cref="AccountRole.HeadOfDelegation"/> for.</param>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult AssignNewHeadOfDelegationUser(int groupId, int userId)
        {
            var group = _groupService.Get(groupId, true);
            var user = _userService.Get(userId);
            var viewModel = _assignNewHeadOfDelegationViewModelBuilder
                .SetUserBeingDeleted(user)
                .SetGroup(group)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_AssignNewHeadOfDelegationModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for assigning a new <see cref="User"/> as a new <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        /// <param name="viewModel">The <see cref="AssignNewUserViewModel"/> to get the new <see cref="User"/> details from.</param>
        /// <returns>_DeleteUserChecksModal.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult AssignNewHeadOfDelegationUser(AssignNewUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            if (ModelState.IsValid)
            {
                var oldHeadOfDelegationUser = _userService.Get(viewModel.UserId.Value);
                var newHeadOfDelegationUser = _userService.Get(viewModel.NewUserId.Value);
                var group = _groupService.Get(viewModel.ContextId, true);
                _deleteUserService.AssignNewHeadOfDelegationUser(group, oldHeadOfDelegationUser, newHeadOfDelegationUser);
                returnResult = DeleteUserChecks(viewModel.UserId.Value);
            }
            else
            {
                returnResult = GetErrorAlertView("Unable to assign new user.");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the _AssignNewDocumentOriginatorModal to assign a new <see cref="User"/>.
        /// </summary>
        /// <param name="documentId">The Id of the <see cref="ImsDocument"/> to assign a new <see cref="ImsDocument.OriginatingUser"/> for.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult AssignNewDocumentOriginatorUser(int documentId)
        {
            var document = _imsDocumentService.Get(documentId);
            var viewModel = _assignNewDocumentOriginatorUserViewModelBuilder
                .SetUserBeingDeleted(document.OriginatingUser)
                .SetDocument(document)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_AssignNewDocumentOriginatorModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for assigning a new <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        /// <param name="viewModel">The <see cref="AssignNewUserViewModel"/> to get the new <see cref="User"/> details from.</param>
        /// <returns>_DeleteUserChecksModal.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult AssignNewDocumentOriginatorUser(AssignNewUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            var userToAssign = _userService.Get(viewModel.NewUserId.Value);
            var document = _imsDocumentService.Get(viewModel.ContextId);

            if (ModelState.IsValid)
            {
                _deleteUserService.AssignNewDocumentOriginatorUser(document, userToAssign);
                returnResult = DeleteUserChecks(viewModel.UserId.Value);
            }
            else
            {
                returnResult = GetErrorAlertView("Unable to assign new user");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the _AssignNewOriginatorOfCollaborationModal to assign a new <see cref="User"/>.
        /// </summary>
        /// <param name="collaborationId">The Id of the <see cref="DocumentCollaboration"/> to assign a new <see cref="DocumentCollaboration.OriginatorUser"/> for.</param>
        /// <param name="userId">The Id of the <see cref="User"/> who is current <see cref="DocumentCollaboration.OriginatorUser"/> .</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult AssignNewOriginatorOfCollaborationUser(int collaborationId, int userId)
        {
            var user = _userService.Get(userId);
            var collaboration = _collaborationService.Get(collaborationId);
            var viewModel = _assignNewOriginatorOfCollaborationViewModelBuilder
                .SetUserBeingDeleted(user)
                .SetCollaboration(collaboration)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_AssignNewOriginatorOfCollaborationModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for assigning new <see cref="DocumentCollaboration.OriginatorUser"/>.
        /// </summary>
        /// <param name="viewModel">The <see cref="AssignNewUserViewModel"/> to get the <see cref="User"/> details from.</param>
        /// <returns>_DeleteUserChecksModal.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult AssignNewOriginatorOfCollaborationUser(AssignNewUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            var userToAssign = _userService.Get(viewModel.NewUserId.Value);
            var collaboration = _collaborationService.Get(viewModel.ContextId);

            if (ModelState.IsValid)
            {
                _deleteUserService.AssignNewCollaborationOriginatorUser(collaboration, userToAssign);
                returnResult = DeleteUserChecks(viewModel.UserId.Value);
            }
            else
            {
                returnResult = GetErrorAlertView("Unable to assign new user");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the <see cref="ErrorAlertView"/> in the instances of errors occurring.
        /// </summary>
        /// <param name="message">The message to display in the error.</param>
        /// <param name="title">The error title.</param>
        /// <returns>The <see cref="ErrorAlertView"/> partial view result.</returns>
        private PartialViewResult GetErrorAlertView(
            string message,
            string title = "System Error")
        {
            Response.StatusCode = 400;
            var error = new ErrorAlertView
            {
                Title = title,
                Message = message
            };

            return error.ErrorPartialViewResult;
        }
    }
}