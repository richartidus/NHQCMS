using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.DistributionLists;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DistributionLists;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.DistributionLists;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for actions related to <see cref="DistributionList"/>.
    /// </summary>
    public class DistributionListController : CmsController
    {
        /// <summary>
        /// Service to work with <see cref="DistributionList"/> objects.
        /// </summary>
        private readonly DistributionListService _distributionListService;

        /// <summary>
        /// Service to work with <see cref="User"/> objects.
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// Service to use when working with URLs.
        /// </summary>
        private readonly IUrlService _urlService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DistributionListController"/> class.
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// <param name="userService">Service to use when working with <see cref="User"/> entities.</param>
        /// <param name="urlService">Service to use when working with URLs.</param>
        public DistributionListController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IUserService userService,
            IUrlService urlService)
            : base(logger, unitOfWork)
        {
            _distributionListService = new DistributionListService(unitOfWork);
            _userService = userService;
            _urlService = urlService;
        }

        /*
        /// <summary>
        /// Gets a list of all available <see cref="DistributionList"/>s.
        /// </summary>
        /// <returns>View containing table of results.</returns>
        [HttpGet]
        [RequireSuperUserOrIsNatoSupportStaff]
        public ActionResult Index()
        {
            var distributionLists = _distributionListService
                .GetAll()
                .ToList()
                .Select(distributionList => new DistributionListItemViewModel(distributionList));

            var viewModel = new DistributionListViewModel(distributionLists)
            {
                IsSuperUser = GetCurrentUser().SuperUser
            };

            return View("Index", viewModel);
        }
        */

        /*
        /// <summary>
        /// Gets a form to create a new <see cref="DistributionList"/>.
        /// </summary>
        /// <returns>View containing form to create a new distribution list.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult New()
        {
            var viewModel = new NewDistributionListViewModelBuilder(_userService, _urlService)
                .Build();
            return View(viewModel);
        }
        */

        /*
        /// <summary>
        /// Processes a request to create a new <see cref="DistributionList"/>.
        /// </summary>
        /// <param name="viewModel">Details of the new <see cref="DistributionList"/> to create.</param>
        /// <returns>Redirect to <see cref="Index"/> on success. View with errors otherwise.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult New(NewDistributionListViewModel viewModel)
        {
            var result = default(ActionResult);

            try
            {
                var domainModel = new NewDistributionListDomainModelBuilder(_userService)
                    .SetViewModel(viewModel)
                    .Build();

                _distributionListService.Save(domainModel);

                result = RedirectToAction("Index");
            }
            catch (ModelInvalidException exception)
            {
                var errorViewModel = new NewDistributionListViewModelBuilder(_userService, _urlService)
                    .SetViewModel(viewModel)
                    .Build();
                result = View(errorViewModel);

                ModelState.AddModelErrors(exception.ModelErrors);
            }

            return result;
        }
        */

        /*
        /// <summary>
        /// Gets a form to update an existing <see cref="DistributionList"/>.
        /// </summary>
        /// <param name="id">Data store ID of the list to update.</param>
        /// <returns>View containing form to update an existing list.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Update(int id)
        {
            var listToUpdate = _distributionListService.Get(id);
            var viewModel = new UpdateDistributionListViewModelBuilder(_userService, _urlService)
                .SetDomainModel(listToUpdate)
                .Build();
            return View(viewModel);
        }
        */

        /*
        /// <summary>
        /// Processes a request to update an existing <see cref="DistributionList"/>.
        /// </summary>
        /// <param name="viewModel">Details of the <see cref="DistributionList"/> to update.</param>
        /// <returns>Redirect to <see cref="Index"/> on success. View with errors otherwise.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Update(UpdateDistributionListViewModel viewModel)
        {
            var result = default(ActionResult);

            try
            {
                var domainModel = new UpdateDistributionListDomainModelBuilder(_userService, _distributionListService)
                    .SetViewModel(viewModel)
                    .Build();

                _distributionListService.Save(domainModel);

                result = RedirectToAction("Index");
            }
            catch (ModelInvalidException exception)
            {
                var errorViewModel = new UpdateDistributionListViewModelBuilder(_userService, _urlService)
                    .SetViewModel(viewModel)
                    .Build();
                result = View(errorViewModel);

                ModelState.AddModelErrors(exception.ModelErrors);
            }

            return result;
        }
        */

        /*
        /// <summary>
        /// Archives an existing list.
        /// </summary>
        /// <param name="id"><see cref="DataStoreEntityBase.Id"/> of the list to archive.</param>
        /// <returns>Confirmation view to archive list.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archive(int id)
        {
            var unarchivedList = _distributionListService.Get(id);
            return View(new ArchiveDistributionListViewModel(unarchivedList));
        }
        */

        /*
        /// <summary>
        /// Processes a request to archive a <see cref="DistributionList"/>.
        /// </summary>
        /// <param name="model">Details of the list to archive.</param>
        /// <returns>Redirect to Index on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(ArchiveDistributionListViewModel model)
        {
            var distributionList = _distributionListService.Get(model.Id);
            _distributionListService.Archive(distributionList);

            return RedirectToAction("Index");
        }
        */

        /*
        /// <summary>
        /// Gets a list of all archived lists.
        /// </summary>
        /// <returns>View containing table of results.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archived()
        {
            var archivedDistributionLists = _distributionListService
                .GetAllArchived()
                .Select(archivedList => new DistributionListItemViewModel(archivedList));

            return View(archivedDistributionLists);
        }
        */

        /*
        /// <summary>
        /// Reinstate an existing list.
        /// </summary>
        /// <param name="id"><see cref="DataStoreEntityBase.Id"/> of the list to reinstate.</param>
        /// <returns>Confirmation view to reinstate list.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Reinstate(int id)
        {
            var archivedDistributionList = _distributionListService.Get(id, true);
            return View(new ArchiveDistributionListViewModel(archivedDistributionList));
        }
        */

        /*
        /// <summary>
        /// Processes a request to reinstate a list.
        /// </summary>
        /// <param name="model">Details of the list to reinstate.</param>
        /// <returns>Redirect to <see cref="Archived"/> on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(ArchiveDistributionListViewModel model)
        {
            var archivedDistributionList = _distributionListService.Get(model.Id, true);
            _distributionListService.Archive(archivedDistributionList, false);

            return RedirectToAction("Archived");
        }
        */

        /*
        /// <summary>
        /// Gets <see cref="User"/>s with <see cref="Statuses.NATO"/> and matching the provided search term.
        /// </summary>
        /// <param name="searchTerm">Term to search users display name for.</param>
        /// <returns>Users matching criteria.</returns>
        [HttpGet]
        public JsonResult SearchNatoUsers(string searchTerm)
        {
            const int maxSearchResults = 100;

            var userModels = _userService
                .SearchNatoUsers(searchTerm)
                .Take(maxSearchResults)
                .OrderBy(user => user.LastName)
                .ThenBy(user => user.FirstName)
                .ToList()
                .Select(natoUser => new PeoplePickerItemViewModel(natoUser));

            return Json(userModels, JsonRequestBehavior.AllowGet);
        }
        */

        /*
        /// <summary>
        /// Gets the row to append a new user to a <see cref="PeoplePickerViewModel"/>.
        /// </summary>
        /// <param name="id">Data store ID of the <see cref="User"/> to add to the list.</param>
        /// <returns>Partial view containing row to append to people picker.</returns>
        [HttpGet]
        [RequireSuperUser]
        public PartialViewResult GetIncludedUserRow(int id)
        {
            var viewModel = new PeoplePickerItemViewModel(_userService.Get(id));
            return PartialView("EditorTemplates/PeoplePickerItemViewModel", viewModel);
        }
        */
    }
}