using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.Accounts;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.EntityServices;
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
        /// Initializes a new instance of the <see cref="AccountController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="notificationService">Service to use for sending notifications.</param>
        public AccountController(ILogger logger, UnitOfWork unitOfWork, INotificationService notificationService)
            : base(logger, unitOfWork)
        {
            _accountService = new AccountService(unitOfWork, notificationService);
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
            var viewModel = new DeleteAccountViewModel(_accountService.Get(id));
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
        public RedirectToRouteResult Delete(DeleteAccountViewModel viewModel)
        {
            // Get the user the account is assigned to before we delete the account, so we can redirect to the users
            // details page after deleting.
            var accountBeingDeleted = _accountService.Get(viewModel.AccountId);
            var accountUser = accountBeingDeleted.User;

            _accountService.Delete(accountBeingDeleted);

            return RedirectToAction("Details", "User", new { id = accountUser.Id });
        }
    }
}