using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Branch;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller to handle <see cref="Branch"/> related actions.
    /// </summary>
    public class BranchController : CmsController
    {
        /// <summary>
        /// Service for interaction with <see cref="Branch"/> entities.
        /// </summary>
        private readonly IBranchService _branchService;

        /// <summary>
        /// Service for interaction with <see cref="User"/> entities.
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// Initializes a new instance of the <see cref="BranchController"/> class.
        /// </summary>
        /// <param name="ilogger">The logger to write messages to.</param>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="branchService">Service for interaction with <see cref="Branch"/> entities.</param>
        /// <param name="userService">Service for interaction with <see cref="User"/> entities.</param>
        public BranchController(
            ILogger ilogger,
            UnitOfWork unitOfWork,
            IBranchService branchService,
            IUserService userService)
            : base(ilogger, unitOfWork)
        {
            _branchService = branchService
                ?? throw new ArgumentNullException(nameof(branchService), "Cannot be null.");
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService), "Cannot be null.");
        }

        /// <summary>
        /// Method for getting the Index page to manage <see cref="Branch">es.</see>
        /// </summary>
        /// <returns>The Index page.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Index()
        {
            var viewModel = GetBranches();
            return View("Index", viewModel);
        }

        /// <summary>
        /// Method for getting the NewBranchModal.
        /// </summary>
        /// <returns>The NewBranchModal.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult New()
        {
            var viewModel = new NewBranchViewModel()
            {
                AvailableHeads = PopulateAvailableHeads(null)
            };
            return View("New", viewModel);
        }

        /// <summary>
        /// Method for creating a new <see cref="Branch"/>.
        /// </summary>
        /// <param name="viewModel">The new <see cref="Branch"/> to save.</param>
        /// <returns>ActionResult.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult New(NewBranchViewModel viewModel)
        {
            var returnResult = default(ActionResult);

            if (ModelState.IsValid)
            {
                // Save to Database.
                var branchHead = _userService.Get(viewModel.HeadOfBranchId.Value);
                var newBranch = new Branch()
                {
                    Name = viewModel.Name,
                    BranchHead = branchHead
                };
                _branchService.Save(newBranch);
                TempData["Message"] = new ProcessViewModelMessage(
                    MessageType.Success,
                    "Successfully created branch");

                // Return to index.
                var returnViewModel = GetBranches();
                returnResult = View("Index", returnViewModel);
            }
            else
            {
                Response.StatusCode = 400;
                viewModel.AvailableHeads = PopulateAvailableHeads(viewModel.HeadOfBranchId.Value);
                returnResult = View("New", viewModel);
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the Update modal for updating a <see cref="Branch"/>.
        /// </summary>
        /// <param name="id">The Id of the <see cref="Branch"/> to update.</param>
        /// <returns>The Update modal.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Update(int id)
        {
            var branchToUpdate = _branchService.Get(id);
            var viewModel = new UpdateBranchViewModel(branchToUpdate);
            if (branchToUpdate.BranchHead == null)
            {
                viewModel.AvailableHeads = PopulateAvailableHeads(null);
            }
            else
            {
                viewModel.AvailableHeads = PopulateAvailableHeads(branchToUpdate.BranchHead.Id);
            }

            return View("Update", viewModel);
        }

        /// <summary>
        /// Method for updating a <see cref="Branch"/>.
        /// </summary>
        /// <param name="viewModel">The <see cref="Branch"/> to update.</param>
        /// <returns>ActionResult.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Update(UpdateBranchViewModel viewModel)
        {
            var returnResult = default(ActionResult);

            if (ModelState.IsValid)
            {
                // Save to database.
                var branchHead = _userService.Get(viewModel.HeadOfBranchId.Value);
                var branchToUpdate = _branchService.Get(viewModel.Id.Value);
                branchToUpdate.Name = viewModel.Name;
                branchToUpdate.BranchHead = branchHead;
                _branchService.Save(branchToUpdate);
                TempData["Message"] = new ProcessViewModelMessage(
                    MessageType.Success,
                    "Successfully updated branch");

                // Return to index.
                var returnViewModel = GetBranches();
                returnResult = View("Index", returnViewModel);
            }
            else
            {
                Response.StatusCode = 400;
                if (viewModel.HeadOfBranchId.HasValue)
                {
                    viewModel.AvailableHeads = PopulateAvailableHeads(viewModel.HeadOfBranchId.Value);
                }
                else
                {
                    viewModel.AvailableHeads = PopulateAvailableHeads(null);
                }

                returnResult = View("Update", viewModel);
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the archived page for all the archived <see cref="Branch"/>.
        /// </summary>
        /// <returns>The archived page.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archived()
        {
            var viewModel = GetBranches(true);
            return View("Archived", viewModel);
        }

        /// <summary>
        /// Method for getting the Archive modal.
        /// </summary>
        /// <param name="id">The Id of the <see cref="Branch"/> to archive.</param>
        /// <returns>The archive modal.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archive(int id)
        {
            var branch = _branchService.Get(id);
            var viewModel = new ArchiveBranchViewModel(id)
            {
                Name = branch.Name
            };
            return View("Archive", viewModel);
        }

        /// <summary>
        /// Method for archiving a <see cref="Branch"/>.
        /// </summary>
        /// <param name="viewModel">The <see cref="Branch"/> to archive.</param>
        /// <returns>ActionResult.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(ArchiveBranchViewModel viewModel)
        {
            var returnResult = default(ActionResult);

            if (ModelState.IsValid)
            {
                // Archive the branch.
                var branchToArchive = _branchService.Get(viewModel.Id.Value);
                _branchService.Archive(branchToArchive);
                TempData["Message"] = new ProcessViewModelMessage(
                    MessageType.Success,
                    "Successfully archived branch");

                // Return to index.
                var returnViewModel = GetBranches();
                returnResult = View("Index", returnViewModel);
            }
            else
            {
                Response.StatusCode = 400;
                returnResult = View("Archive", viewModel);
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the Reinstate modal for reinstating a <see cref="Branch"/>.
        /// </summary>
        /// <param name="id">The Id of the <see cref="Branch"/> to reinstate.</param>
        /// <returns>The reinstate modal</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Reinstate(int id)
        {
            var branch = _branchService.Get(id, true);
            var viewModel = new ArchiveBranchViewModel(id)
            {
                Name = branch.Name
            };
            return View("Reinstate", viewModel);
        }

        /// <summary>
        /// Method for reinstating a <see cref="Branch"/>.
        /// </summary>
        /// <param name="viewModel">The <see cref="Branch"/> to reinstate.</param>
        /// <returns>ActionResult.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(ArchiveBranchViewModel viewModel)
        {
            var returnResult = default(ActionResult);

            if (ModelState.IsValid)
            {
                // Reinstate the branch.
                var branchToReinstate = _branchService.Get(viewModel.Id.Value, true);
                _branchService.Archive(branchToReinstate, false);
                TempData["Message"] = new ProcessViewModelMessage(
                    MessageType.Success,
                    "Successfully reinstated branch");

                // Return to archived.
                var returnViewModel = GetBranches(true);
                returnResult = View("Archived", returnViewModel);
            }
            else
            {
                Response.StatusCode = 400;
                returnResult = View("Reinstate", viewModel);
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting all of the branches to construct view models.
        /// </summary>
        /// <param name="onlyArchivedBranches">Optional boolean for getting only archived branches.</param>
        /// <returns>All the branches.</returns>
        private IEnumerable<BranchViewModel> GetBranches(bool onlyArchivedBranches = false)
        {
            var returnResult = new List<BranchViewModel>()
                .AsEnumerable();

            if (onlyArchivedBranches)
            {
                returnResult = _branchService
                .GetArchivedEntities()
                .ToList()
                .Select(branch => new BranchViewModel(branch));
            }
            else
            {
                returnResult = _branchService.GetAll()
                .ToList()
                .Select(branch => new BranchViewModel(branch));
            }

            return returnResult;
        }

        /// <summary>
        /// Method for building the availabel heads select list.
        /// </summary>
        /// <param name="id">The optional Id of the preselected head.</param>
        /// <returns>A build select list</returns>
        private SelectList PopulateAvailableHeads(int? id)
        {
            var returnResult = default(SelectList);

            var availableHeads = _userService.GetAll()
                .Where(user => user.Accounts.Any(account => account.Status == AccountStatus.Activated))
                .ToList()
                .AsEnumerable();

            if (id.HasValue)
            {
                returnResult = new SelectList(availableHeads, "Id", "DisplayName", id.Value);
            }
            else
            {
                returnResult = new SelectList(availableHeads, "Id", "DisplayName");
            }

            return returnResult;
        }
    }
}