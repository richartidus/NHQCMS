using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.Accounts;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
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
        public AccountController(ILogger logger, UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _accountService = new AccountService(unitOfWork);
        }

        /// <summary>
        /// Gets confirmation page to delete an <see cref="Account"/>.
        /// </summary>
        /// <param name="id">Data store ID of the <see cref="Account"/> to delete.</param>
        /// <returns>View containing confirmation to delete account.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Delete(int id)
        {
            var viewModel = new DeleteAccountViewModel(_accountService.Get(id));
            return View(viewModel);
        }
    }
}