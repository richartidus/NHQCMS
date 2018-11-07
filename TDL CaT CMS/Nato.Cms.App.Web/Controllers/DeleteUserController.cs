using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.UserService.DeleteUser;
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
        /// Validator for checking to see if a <see cref="User"/> can be deleted.
        /// </summary>
        private readonly DeleteUserValidator _deleteUserValidator;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserChecksViewModelBuilder"/>
        /// </summary>
        private DeleteUserChecksViewModelBuilder _deleteUserChecksViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="AssignNewUserViewModel"/> to assign a <see cref="User"/> to a <see cref="CmsGlobalRole"/>.
        /// </summary>
        private AssignNewGlobalRoleHolderViewModelBuilder _assignNewGlobalRoleUserViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="AssignNewUserViewModel"/> to assign a <see cref="User"/> as the <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        private AssignNewDocumentOriginatorViewModelBuilder _assignNewDocumentOriginatorUserViewModelBuilder;

        /// <summary>
        /// Service for interaction with <see cref="CmsGlobalRole"/> entities.
        /// </summary>
        private ICmsGlobalRoleService _cmsGlobalRoleService;

        /// <summary>
        /// Permission checker to check for permissions.
        /// </summary>
        private IPermissionChecker _permissionChecker;

        /// <summary>
        /// Service for interaction with <see cref="ImsDocument"/> entities.
        /// </summary>
        private IImsDocumentService _imsDocumentService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        /// <param name="userService">Service for interaction with <see cref="User"/> entities.</param>
        /// <param name="cmsGlobalRoleService">Service for interaction with <see cref="CmsGlobalRole"/> entities.</param>
        /// <param name="permissionChecker">Permission checker to check for permissions.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        public DeleteUserController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IUserService userService,
            ICmsGlobalRoleService cmsGlobalRoleService,
            IPermissionChecker permissionChecker,
            IImsDocumentService imsDocumentService)
            : base(logger, unitOfWork)
        {
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService), "Cannot be null");
            _cmsGlobalRoleService = cmsGlobalRoleService
                ?? throw new ArgumentNullException(nameof(cmsGlobalRoleService), "Cannot be null");
            _permissionChecker = permissionChecker
                ?? throw new ArgumentNullException(nameof(permissionChecker), "Cannot be null");
            _imsDocumentService = imsDocumentService
                ?? throw new ArgumentNullException(nameof(imsDocumentService), "Cannot be null");
            _deleteUserValidator = new DeleteUserValidator(unitOfWork, permissionChecker);
            _deleteUserChecksViewModelBuilder = new DeleteUserChecksViewModelBuilder(_deleteUserValidator);
            _assignNewGlobalRoleUserViewModelBuilder = new AssignNewGlobalRoleHolderViewModelBuilder(unitOfWork);
            _assignNewDocumentOriginatorUserViewModelBuilder = new AssignNewDocumentOriginatorViewModelBuilder(_deleteUserValidator.DocumentOriginatorValidator);
        }

        /// <summary>
        /// Method for getting the DeleteUserChecksModal.
        /// </summary>
        /// <param name="id">The Id of the <see cref="User"/> to delete.</param>
        /// <returns>The delete <see cref="User"/> checks modal.</returns>
        [HttpGet]
        public ActionResult DeleteUserChecks(int id)
        {
            var userToDelete = _userService.Get(id);
            var deleteRequest = _userService.GetDeleteUserRequest(userToDelete);
            var viewModel = _deleteUserChecksViewModelBuilder
                .SetDomainModel(deleteRequest)
                .Build();

            return PartialView("~/Views/User/_DeleteUserChecksModal.cshtml", viewModel);
        }

        /// <summary>
        /// Gets the confirm delete modal for deleting a <see cref="User"/>.
        /// </summary>
        /// <param name="id">The Id of the <see cref="User"/> to delete.</param>
        /// <returns>A partial view.</returns>
        [HttpGet]
        public ActionResult ConfirmDeleteUser(int id)
        {
            var returnResult = default(ActionResult);
            var userToDelete = _userService.Get(id);
            if (userToDelete != GetCurrentUser() &&
                _deleteUserValidator.CanUserBeDeleted(userToDelete))
            {
                var viewModel = new DeleteUserViewModel(userToDelete);
                returnResult = PartialView("~/Views/User/_ConfirmDeleteUserModal.cshtml", viewModel);
            }
            else if (_deleteUserValidator.CanUserBeDeleted(userToDelete) == false)
            {
                Response.StatusCode = 400;
                var error = new ErrorAlertView
                {
                    Title = "System Error",
                    Message = "Actions have not been resolved."
                };

                returnResult = error.ErrorPartialViewResult;
            }
            else if (id == GetCurrentUser().Id)
            {
                Response.StatusCode = 400;
                var error = new ErrorAlertView
                {
                    Title = "System Error",
                    Message = "You cannot delete yourself."
                };

                returnResult = error.ErrorPartialViewResult;
            }

            return returnResult;
        }

        /// <summary>
        /// Method for deleting a <see cref="User"/>.
        /// </summary>
        /// <param name="viewModel">The viewModel to get the <see cref="User"/> details from.</param>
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
                    _deleteUserValidator.CanUserBeDeleted(userToDelete))
                {
                    _userService.DeleteUser(userToDelete);
                    ProvideFeedback(MessageType.Success, "Successfully deleted user");
                }
                else if (_deleteUserValidator.CanUserBeDeleted(userToDelete) == false)
                {
                    Response.StatusCode = 400;
                    var error = new ErrorAlertView
                    {
                        Title = "System Error",
                        Message = $"User cannot be deleted until all actions have been resolved."
                    };

                    returnResult = error.ErrorPartialViewResult;
                }
                else if (userToDelete.Id == GetCurrentUser().Id)
                {
                    Response.StatusCode = 400;
                    var error = new ErrorAlertView
                    {
                        Title = "System Error",
                        Message = $"Unable to delete own user."
                    };

                    returnResult = error.ErrorPartialViewResult;
                }

            }
            else
            {
                Response.StatusCode = 400;
                var error = new ErrorAlertView
                {
                    Title = "System Error",
                    Message = $"Unable to delete {viewModel.UserName}."
                };

                returnResult = error.ErrorPartialViewResult;
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the AssignNewGlobalRoleHolderModal to assign a new <see cref="User"/> based on the context.
        /// </summary>
        /// <param name="id">The Id of the <see cref="User"/> being deleted.</param>
        /// <param name="context">The context in which to reassign the global role holder.</param>
        /// <returns>Modal contents.</returns>
        [HttpGet]
        public ActionResult AssignNewGlobalRoleUser(int id, AssignNewUserContext context)
        {
            if (context.IsNewGlobalRole() == false)
            {
                throw new InvalidOperationException("The context must be a type of New CmsGlobalRole");
            }

            var user = _userService.Get(id);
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
                Response.StatusCode = 400;
                var error = new ErrorAlertView
                {
                    Title = "System Error",
                    Message = $"Unable to assign new user."
                };

                returnResult = error.ErrorPartialViewResult;
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the AssignNewDocumentOriginatorModal to assign a new <see cref="User"/> based on the context.
        /// </summary>
        /// <param name="id">The Id of the <see cref="ImsDocument"/> to assign a new originator for.</param>
        /// <returns>Modal contents.</returns>
        [HttpGet]
        public ActionResult AssignNewDocumentOriginatorUser(int id)
        {
            var document = _imsDocumentService.Get(id);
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
                if (viewModel.Context.Value == AssignNewUserContext.NewDocumentOriginator)
                {
                    _imsDocumentService.AssignNewDocumentOriginatorUser(document, userToAssign);
                }

                returnResult = DeleteUserChecks(viewModel.UserId.Value);
            }
            else
            {
                Response.StatusCode = 400;
                var error = new ErrorAlertView
                {
                    Title = "System Error",
                    Message = $"Unable to assign new user."
                };

                returnResult = error.ErrorPartialViewResult;
            }

            return returnResult;
        }
    }
}