using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Accounts;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller containing endpoints related to <see cref="Account"/>.
    /// </summary>
    public class AccountController : CmsController
    {
        /// <summary>
        /// Service to use when working with <see cref="Account"/> entities.
        /// </summary>
        private readonly AccountService _accountService;

        /// <summary>
        /// Builder to use when creating <see cref="DeleteAccountViewModel"/> objects.
        /// </summary>
        private readonly DeleteAccountViewModelBuilder _deleteAccountViewModelBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="notificationService">Service to use for sending notifications.</param>
        public AccountController(ILogger logger, UnitOfWork unitOfWork, INotificationService notificationService)
            : base(logger, unitOfWork)
        {
            _accountService = new AccountService(unitOfWork, notificationService);
            _deleteAccountViewModelBuilder = new DeleteAccountViewModelBuilder(unitOfWork);
        }

        /// <summary>
        /// Gets confirmation page to delete an <see cref="Account"/>.
        /// </summary>
        /// <param name="id">Data store ID of the <see cref="Account"/> to delete.</param>
        /// <returns>View containing confirmation to delete account.</returns>
        [HttpGet]
        [RequireCurrentOrSuperUserOrGroupManagePermission("id", ResolverIdSource.AccountId)]
        public ViewResult Delete(int id)
        {
            var domainModel = _accountService.Get(id);
            var viewModel = _deleteAccountViewModelBuilder
                .WithAccount(domainModel)
                .IsLastHod(_accountService.IsLastHodOfParticipatingEntity(domainModel))
                .Build();

            return View(viewModel);
        }

        /// <summary>
        /// Processes a request to delete an <see cref="Account"/>.
        /// </summary>
        /// <param name="viewModel">Details of the <see cref="Account"/> to delete.</param>
        /// <returns>Redirect to <see cref="UserController.Details"/>.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireCurrentOrSuperUserOrGroupManagePermission(
            nameof(DeleteAccountViewModel.AccountId), ResolverIdSource.AccountId)]
        public ActionResult Delete(DeleteAccountViewModel viewModel)
        {
            ActionResult result = RedirectToAction("Details", "User", new { id = viewModel.UserId });

            // Get the user the account is assigned to before we delete the account, so we can redirect to the users
            // details page after deleting.
            var accountBeingDeleted = _accountService.Get(viewModel.AccountId);
            var accountUser = accountBeingDeleted.User;

            try
            {
                DeleteAccount(viewModel, accountBeingDeleted);
            }
            catch (ModelInvalidException modelInvalidException)
            {
                ModelState.AddModelErrors(modelInvalidException.ModelErrors);
                result = View(_deleteAccountViewModelBuilder
                    .WithViewModel(viewModel)
                    .WithAccount(accountBeingDeleted)
                    .IsLastHod(_accountService.IsLastHodOfParticipatingEntity(accountBeingDeleted))
                    .Build());
            }

            return result;
        }

        /// <summary>
        /// Processes a request to delete an <see cref="Account"/>.
        /// </summary>
        /// <param name="viewModel">Details of the <see cref="Account"/> to delete.</param>
        /// <returns>Don't know yet</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireCurrentOrSuperUserOrGroupManagePermission(
            nameof(DeleteAccountViewModel.AccountId), ResolverIdSource.AccountId)]
        public ActionResult SilentDelete(DeleteAccountViewModel viewModel)
        {
            ActionResult result = RedirectToAction("Details", "User", new { id = viewModel.UserId });

            // Get the user the account is assigned to before we delete the account, so we can redirect to the users
            // details page after deleting.
            var accountBeingDeleted = _accountService.Get(viewModel.AccountId);
            var accountUser = accountBeingDeleted.User;

            try
            {
                DeleteAccount(viewModel, accountBeingDeleted);
            }
            catch (ModelInvalidException modelInvalidException)
            {
                ModelState.AddModelErrors(modelInvalidException.ModelErrors);
                result = View(_deleteAccountViewModelBuilder
                    .WithViewModel(viewModel)
                    .WithAccount(accountBeingDeleted)
                    .IsLastHod(_accountService.IsLastHodOfParticipatingEntity(accountBeingDeleted))
                    .Build());
            }

            return result;
        }

        /// <summary>
        /// Provide the valid user types available to a user, from their access request.
        /// </summary>
        /// <param name="viewModel">Access request to derive user types from.</param>
        /// <returns>User types available to a user, from their access request.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public JsonResult NominateHod(NominateHodJsonRequestViewModel viewModel)
        {
            var result = default(JsonContainer);
            var groupId = _accountService.Get(viewModel.currentHodAccountId).GroupId;
            var currentUser = GetCurrentUser();
            var hodAccount = currentUser.Accounts.Where(account => account.Id == viewModel.currentHodAccountId).FirstOrDefault();
            var groupManagerAccount = currentUser.Accounts.Where(account => account.GroupId == groupId && account.Role == AccountRole.GroupManager).FirstOrDefault();

            // if (GetCurrentUser().Accounts.Any(account => account.Id == viewModel.currentHodAccountId) == false)
            if (hodAccount == null && groupManagerAccount == null && currentUser.SuperUser == false)
            {
                result = new JsonContainer
                {
                    Success = false,
                    ErrorMessage = "Access Denied."
                };
            }
            else
            {
                try
                {
                    _accountService.AssignHod(viewModel.currentHodAccountId, viewModel.nomineeAccountId);
                    result = new JsonContainer
                    {
                        Success = true,
                    };
                }
                catch (Exception exception)
                {
                    result = new JsonContainer
                    {
                        Success = false,
                        ErrorMessage = exception.Message
                    };
                }
            }

            return Json(result);
        }

        /// <summary>
        /// Delete the account, validating that a new <see cref="AccountRole.HeadOfDelegation"/> has been selected if necessary.
        /// </summary>
        /// <param name="viewModel">View model containing details of the delete operation.</param>
        /// <param name="accountBeingDeleted">The account that is being deleted.</param>
        /// <exception cref="ModelInvalidException">
        /// Thrown if a <see cref="DeleteAccountViewModel.SelectedHod"/> has not been selected when required.
        /// </exception>
        private void DeleteAccount(DeleteAccountViewModel viewModel, Account accountBeingDeleted)
        {
            if (_accountService.IsLastHodOfParticipatingEntity(accountBeingDeleted))
            {
                if (viewModel.SelectedHod.HasValue)
                {
                    var newHod = UnitOfWork.GetRepository<Account>().Get(viewModel.SelectedHod.Value);
                    _accountService.DeleteWithNewHod(accountBeingDeleted, newHod);
                }
                else
                {
                    throw new ModelInvalidException(nameof(viewModel.SelectedHod), "A new Head of Delegation is required.");
                }
            }
            else
            {
                _accountService.Delete(accountBeingDeleted);
            }
        }
    }
}