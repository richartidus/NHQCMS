using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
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
        /// Builder for building a <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        private AssignNewUserViewModelBuilder _assignNewUserViewModelBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        /// <param name="userService">Service for interaction with <see cref="User"/> entities.</param>
        public DeleteUserController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IUserService userService)
            : base(logger, unitOfWork)
        {
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService), "Cannot be null");
            _deleteUserValidator = new DeleteUserValidator(unitOfWork);
            _deleteUserChecksViewModelBuilder = new DeleteUserChecksViewModelBuilder(_deleteUserValidator);
            _assignNewUserViewModelBuilder = new AssignNewUserViewModelBuilder(unitOfWork);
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
                .SetUser(userToDelete)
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
        /// Method for getting the AssignNewUserModal to assign a new <see cref="User"/> based on the context.
        /// </summary>
        /// <param name="id">The Id of the <see cref="User"/> being deleted.</param>
        /// <param name="context">The context in which the change the <see cref="User"/> in.</param>
        /// <returns>Modal contents.</returns>
        [HttpGet]
        public ActionResult AssignNewUser(int id, AssignNewUserContext context)
        {
            ValidateNewUserContext(id, context);
            var user = _userService.Get(id);
            var viewModel = _assignNewUserViewModelBuilder
                .SetBuildContext(context)
                .SetUserBeingDeleted(user)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_AssignNewUserModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for assigning a new <see cref="User"/> to the context provided in the view model.
        /// </summary>
        /// <param name="viewModel">The view model to get the new <see cref="User"/> details from.</param>
        /// <returns>Delete <see cref="User"/> checks modal.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult AssignNewUser(AssignNewUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);

            if (ModelState.IsValid)
            {
                switch (viewModel.Context)
                {
                    case AssignNewUserContext.NewDirector:
                    case AssignNewUserContext.NewDeputyDirector:
                    case AssignNewUserContext.NewNationalCoViceChairman:
                    case AssignNewUserContext.NewDgims:
                    case AssignNewUserContext.NewiHubPublisher:
                        AssignNewGlobalRole(viewModel);
                        break;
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
        /// Method for assigning a new <see cref="User"/> to a <see cref="CmsGlobalRole"/>.
        /// </summary>
        /// <param name="viewModel">The view model to get the details of the new <see cref="CmsGlobalRole"/> holder from.</param>
        private void AssignNewGlobalRole(AssignNewUserViewModel viewModel)
        {
            var newRoleHolder = _userService.Get(viewModel.NewUserId.Value);
            ValidateUserIsSupportStaff(newRoleHolder);
            var roleToReassign = default(CmsGlobalRole);
            switch (viewModel.Context)
            {
                case AssignNewUserContext.NewDirector:
                    roleToReassign = UnitOfWork.GetRepository<CmsGlobalRole>().Get()
                        .Single(role => role.Role == GlobalRole.Director);
                    break;
                case AssignNewUserContext.NewDeputyDirector:
                    roleToReassign = UnitOfWork.GetRepository<CmsGlobalRole>().Get()
                        .Single(role => role.Role == GlobalRole.DeputyDirector);
                    break;
                case AssignNewUserContext.NewNationalCoViceChairman:
                    roleToReassign = UnitOfWork.GetRepository<CmsGlobalRole>().Get()
                        .Single(role => role.Role == GlobalRole.NationalCoViceChairman);
                    break;
                case AssignNewUserContext.NewDgims:
                    roleToReassign = UnitOfWork.GetRepository<CmsGlobalRole>().Get()
                        .Single(role => role.Role == GlobalRole.Dgims);
                    break;
                case AssignNewUserContext.NewiHubPublisher:
                    roleToReassign = UnitOfWork.GetRepository<CmsGlobalRole>().Get()
                        .Single(role => role.Role == GlobalRole.iHubPublishing);
                    break;
            }

            roleToReassign.User = newRoleHolder;
            UnitOfWork.GetRepository<CmsGlobalRole>().Save(roleToReassign);
        }

        /// <summary>
        /// Validates whether the given <see cref="User"/> is <see cref="SupportStaff"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to validate.</param>
        private void ValidateUserIsSupportStaff(User user)
        {
            var participatingEntity = user.GetUserOwner();
            var supportStaff = UnitOfWork.GetRepository<SupportStaff>().Get();
            var isSupportStaff = supportStaff.Any(u => u.Id == participatingEntity.Id);
            if (isSupportStaff == false)
            {
                throw new InvalidOperationException("The selected user is not a Support Staff User");
            }
        }

        /// <summary>
        /// Ensures that a new <see cref="User"/> does need to be assigned.
        /// </summary>
        /// <param name="id">The Id of the <see cref="User"/> to delete.</param>
        /// <param name="context">The context in which a new <see cref="User"/> needs to be assigned.</param>
        private void ValidateNewUserContext(int id, AssignNewUserContext context)
        {
            var userToDelete = _userService.Get(id);
            var deleteRequest = _userService.GetDeleteUserRequest(userToDelete);

            switch (context)
            {
                case AssignNewUserContext.NewDirector:
                    if (deleteRequest.GlobalRoleCheck.IsDirector == false)
                    {
                        throw new InvalidOperationException("Cannot assign a new Director as user does not have the Director role.");
                    }

                    break;

                case AssignNewUserContext.NewDeputyDirector:
                    if (deleteRequest.GlobalRoleCheck.IsDeputyDirector == false)
                    {
                        throw new InvalidOperationException("Cannot assign a new Deputy Director as user does not have the Deputy Director role.");
                    }

                    break;

                case AssignNewUserContext.NewNationalCoViceChairman:
                    if (deleteRequest.GlobalRoleCheck.IsNationalCoViceChairman == false)
                    {
                        throw new InvalidOperationException("Cannot assign a new National Co Vice Chairman as user does not have the National Co Vice Chairman role.");
                    }

                    break;

                case AssignNewUserContext.NewDgims:
                    if (deleteRequest.GlobalRoleCheck.IsDgims == false)
                    {
                        throw new InvalidOperationException("Cannot assign a new Dgims as user does not have the Dgims role.");
                    }

                    break;

                case AssignNewUserContext.NewiHubPublisher:
                    if (deleteRequest.GlobalRoleCheck.IsLastiHubPublishingMember == false)
                    {
                        throw new InvalidOperationException("Cannot assign a new iHub Publisher as user either does not have the iHub Publisher role or they are not the last iHub Publisher.");
                    }

                    break;

                case AssignNewUserContext.Undefined:
                    throw new ArgumentNullException(nameof(context), "Is not set.");
            }
        }
    }
}