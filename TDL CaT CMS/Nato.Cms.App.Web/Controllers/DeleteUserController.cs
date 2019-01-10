using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;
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
        /// Builder for building a <see cref="DeleteUserChecksViewModelBuilder"/>
        /// </summary>
        private readonly IDeleteUserChecksViewModelBuilder _deleteUserChecksViewModelBuilder;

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
        /// Service for interaction with <see cref="Group"/> entities.
        /// </summary>
        private readonly IGroupService _groupService;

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
        /// <param name="cmsGlobalRoleService">Service for interaction with <see cref="CmsGlobalRole"/> entities.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        /// <param name="deleteUserChecksViewModelBuilder">Builder for building a <see cref="DeleteUserChecksViewModel"/>.</param>
        /// <param name="globalRoleHolderViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new global role holder.</param>
        /// <param name="documentOriginatorViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new document originator.</param>
        /// <param name="assignNewHeadOfBranchViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new head of branch.</param>
        /// <param name="assignNewGroupManagerViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new group manager.</param>
        /// <param name="assignNewHeadOfDelegationViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new head of delegation.</param>
        /// <param name="branchService">Service for interaction with <see cref="Branch"/> entitites.</param>
        /// <param name="deleteUserService">Service for deleting a <see cref="User"/>.</param>
        /// <param name="groupService">Service for interaction with <see cref="Group"/> entities.</param>
        /// <param name="originatorOfCollaborationViewModelBuilder">Builder for building a <see cref="DeleteUserOriginatorOfCollaborationViewModel"/>.</param>
        public DeleteUserController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IUserService userService,
            ICmsGlobalRoleService cmsGlobalRoleService,
            IImsDocumentService imsDocumentService,
            IDeleteUserChecksViewModelBuilder deleteUserChecksViewModelBuilder,
            IAssignNewGlobalRoleHolderViewModelBuilder globalRoleHolderViewModelBuilder,
            IAssignNewDocumentOriginatorViewModelBuilder documentOriginatorViewModelBuilder,
            IAssignNewHeadOfBranchViewModelBuilder assignNewHeadOfBranchViewModelBuilder,
            IAssignNewGroupManagerViewModelBuilder assignNewGroupManagerViewModelBuilder,
            IAssignNewHeadOfDelegationViewModelBuilder assignNewHeadOfDelegationViewModelBuilder,
            IBranchService branchService,
            IDeleteUserService deleteUserService,
            IGroupService groupService,
            IDeleteUserOriginatorOfCollaborationViewModelBuilder originatorOfCollaborationViewModelBuilder)
            : base(logger, unitOfWork)
        {
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService), "Cannot be null");
            _cmsGlobalRoleService = cmsGlobalRoleService
                ?? throw new ArgumentNullException(nameof(cmsGlobalRoleService), "Cannot be null");
            _imsDocumentService = imsDocumentService
                ?? throw new ArgumentNullException(nameof(imsDocumentService), "Cannot be null");
            _deleteUserChecksViewModelBuilder = deleteUserChecksViewModelBuilder
                ?? throw new ArgumentNullException(nameof(deleteUserChecksViewModelBuilder), "Cannot be null");
            _assignNewGlobalRoleUserViewModelBuilder = globalRoleHolderViewModelBuilder
                ?? throw new ArgumentNullException(nameof(globalRoleHolderViewModelBuilder), "Cannot be null");
            _assignNewDocumentOriginatorUserViewModelBuilder = documentOriginatorViewModelBuilder
                ?? throw new ArgumentNullException(nameof(documentOriginatorViewModelBuilder), "Cannot be null");
            _deleteUserService = deleteUserService
                ?? throw new ArgumentNullException(nameof(deleteUserService), "Cannot be null");
            _assignNewHeadOfDelegationViewModelBuilder = assignNewHeadOfDelegationViewModelBuilder
                ?? throw new ArgumentNullException(nameof(assignNewHeadOfDelegationViewModelBuilder), "Cannot be null");
            _branchService = branchService
                ?? throw new ArgumentNullException(nameof(branchService), "Cannot be null");
            _assignNewHeadOfBranchViewModelBuilder = assignNewHeadOfBranchViewModelBuilder
                ?? throw new ArgumentNullException(nameof(assignNewHeadOfBranchViewModelBuilder), "Cannot be null");
            _groupService = groupService
                ?? throw new ArgumentNullException(nameof(groupService), "Cannot be null");
            _assignNewGroupManagerViewModelBuilder = assignNewGroupManagerViewModelBuilder
                ?? throw new ArgumentNullException(nameof(assignNewGroupManagerViewModelBuilder), "Cannot be null");
            _originatorOfCollaborationViewModelBuilder = originatorOfCollaborationViewModelBuilder
                ?? throw new ArgumentNullException(nameof(originatorOfCollaborationViewModelBuilder), "Cannot be null");
        }

        /// <summary>
        /// Method for getting the delete user checks modal.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> to delete.</param>
        /// <returns>The delete <see cref="User"/> checks modal.</returns>
        [HttpGet]
        public ActionResult DeleteUserChecks(int userId)
        {
            var userToDelete = _userService.Get(userId);
            var deleteRequest = _deleteUserService.GetDeleteUserRequest(userToDelete);
            var viewModel = _deleteUserChecksViewModelBuilder
                .SetUser(userToDelete)
                .SetDomainModel(deleteRequest)
                .Build();

            return PartialView("~/Views/User/_DeleteUserChecksModal.cshtml", viewModel);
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
            var viewModel = _originatorOfCollaborationViewModelBuilder
                .SetUser(user)
                .Build();
            return PartialView("~/Views/User/DeleteUserChecks/_OriginatorOfCollaborationPanel.cshtml", viewModel);
        }

        /// <summary>
        /// Gets the confirm delete modal for deleting a <see cref="User"/>.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> to delete.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult ConfirmDeleteUser(int userId)
        {
            var returnResult = default(ActionResult);
            var userToDelete = _userService.Get(userId);
            if (userToDelete != GetCurrentUser() &&
                _deleteUserService.CanUserBeDeleted(userToDelete))
            {
                var viewModel = new DeleteUserViewModel(userToDelete);
                returnResult = PartialView("~/Views/User/_ConfirmDeleteUserModal.cshtml", viewModel);
            }
            else if (_deleteUserService.CanUserBeDeleted(userToDelete) == false)
            {
                returnResult = GetErrorAlertView("Actions have not been resolved.");
            }
            else if (userId == GetCurrentUser().Id)
            {
                returnResult = GetErrorAlertView("You cannot delete yourself.");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for deleting a <see cref="User"/>.
        /// </summary>
        /// <param name="viewModel">The view model to get the <see cref="User"/> details from.</param>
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
                    returnResult = GetErrorAlertView("User cannot be deleted until all actions have been resolved.");
                }
                else if (userToDelete.Id == GetCurrentUser().Id)
                {
                    Response.StatusCode = 400;
                    returnResult = GetErrorAlertView("Unable to delete own user.");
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
        /// Method for getting the assign new global role holder modal to assign a new <see cref="User"/> based on the context.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <param name="context">The context in which to reassign the global role holder.</param>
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
        /// <param name="viewModel">The view model to get the new <see cref="User"/> details from.</param>
        /// <returns>Delete <see cref="User"/> checks modal.</returns>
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
                returnResult = GetErrorAlertView("Unable to assign new user.");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting assign new head of branch modal to assign a new <see cref="User"/> based on the context.
        /// </summary>
        /// <param name="branchId">The Id of the <see cref="Branch"/> to assign a new <see cref="Branch.BranchHead"/> for.</param>
        /// <returns>Modal contents.</returns>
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
        /// <param name="viewModel">The view model to get the new <see cref="User"/> details from.</param>
        /// <returns>Delete <see cref="User"/> checks modal.</returns>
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
                returnResult = GetErrorAlertView("Unable to assign new user.");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting assign new group manager modal to assign a new <see cref="User"/> based on the context.
        /// </summary>
        /// <param name="groupId">The Id of the <see cref="Group"/> to assign a new <see cref="AccountRole.GroupManager"/> for.</param>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>Modal contents.</returns>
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
        /// <param name="viewModel">The view model to get the new <see cref="User"/> details from.</param>
        /// <returns>Delete <see cref="User"/> checks modal.</returns>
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
        /// Method for getting assign new head of delegation modal to assign a new <see cref="User"/> based on the context.
        /// </summary>
        /// <param name="groupId">The Id of the <see cref="Group"/> to assign a new <see cref="AccountRole.HeadOfDelegation"/> for.</param>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>Modal contents.</returns>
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
        /// <param name="viewModel">The view model to get the new <see cref="User"/> details from.</param>
        /// <returns>Delete <see cref="User"/> checks modal.</returns>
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
        /// Method for getting the assign new document originator modal to assign a new <see cref="User"/> based on the context.
        /// </summary>
        /// <param name="documentId">The Id of the <see cref="ImsDocument"/> to assign a new originator for.</param>
        /// <returns>Modal contents.</returns>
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
        /// Method for assigning a new <see cref="User"/> to a document as an originator.
        /// </summary>
        /// <param name="viewModel">The view model to get the new <see cref="User"/> details from.</param>
        /// <returns>Delete <see cref="User"/> checks modal.</returns>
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
                returnResult = GetErrorAlertView("Unable to assign new user.");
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