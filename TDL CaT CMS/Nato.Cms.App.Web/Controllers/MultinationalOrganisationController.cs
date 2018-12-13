using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.MultinationalOrganisations;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller used for managing <see cref="MultinationalOrganisation"/> entities.
    /// </summary>
    public class MultinationalOrganisationController : CmsController
    {
        /// <summary>
        /// Service for interacting with <see cref="MultinationalOrganisation"/> entities.
        /// </summary>
        private readonly MultinationalOrganisationService _multinationalOrganisationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MultinationalOrganisationController"/> class.
        /// </summary>
        /// <param name="logger">Logger for logging information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        /// <param name="permissionChecker">Permission Checker.</param>
        public MultinationalOrganisationController(
            ILogger logger,
            UnitOfWork unitOfWork,
            ISharePointWebService sharePointWebService,
            PermissionChecker permissionChecker)
            : base(logger, unitOfWork)
        {
            _multinationalOrganisationService = new MultinationalOrganisationService(unitOfWork, sharePointWebService, PermissionChecker);
        }

        /// <summary>
        /// Returns view with list of active <see cref="MultinationalOrganisation"/> entities.
        /// </summary>
        /// <returns>View with list of active <see cref="MultinationalOrganisation"/> entities.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var entities = _multinationalOrganisationService.GetAll()
                .ToList()
                .Select(entity => new MultinationalOrganisationItemViewModel(entity))
                .OrderBy(entity => entity.Name);

            var viewModel = new MultinationalOrganisationViewModel(entities)
            {
                IsSuperUser = GetCurrentUser().SuperUser
            };

            return View(viewModel);
        }

        /// <summary>
        /// Returns a view for creating new <see cref="MultinationalOrganisation"/> entity.
        /// </summary>
        /// <returns>View for creating new <see cref="MultinationalOrganisation"/> entity.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult New()
        {
            return View(new MultinationalOrganisationItemViewModel());
        }

        /// <summary>
        /// Creates a new <see cref="MultinationalOrganisation"/> based on the view model supplied.
        /// </summary>
        /// <param name="viewModel"><see cref="MultinationalOrganisation"/> to create.</param>
        /// <returns>View depending on action result.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")] MultinationalOrganisationItemViewModel viewModel)
        {
            ActionResult result = View(viewModel);

            if (ModelState.IsValid)
            {
                try
                {
                    _multinationalOrganisationService.Create(viewModel.ToDomainModel());
                    result = RedirectToAction("Index");
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                }
            }

            return result;
        }

        /// <summary>
        /// Returns a view for editing a<see cref="MultinationalOrganisation"/> entity.
        /// </summary>
        /// <param name="id">Id of the <see cref="MultinationalOrganisation"/> to update.</param>
        /// <returns>Page showing the success of the update operation.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Update(int id)
        {
            var updateEntity = _multinationalOrganisationService.Get(id);
            return View(new MultinationalOrganisationItemViewModel(updateEntity));
        }

        /// <summary>
        /// Updates a <see cref="MultinationalOrganisation"/> based on the view model supplied.
        /// </summary>
        /// <param name="viewModel"><see cref="MultinationalOrganisation"/> to update.</param>
        /// <returns>Depending on success a different action result.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Update(MultinationalOrganisationItemViewModel viewModel)
        {
            ActionResult returnResult = View(viewModel);

            if (ModelState.IsValid)
            {
                try
                {
                    var updateEntity = _multinationalOrganisationService.Get(viewModel.Id);
                    var currentName = updateEntity.Name;

                    var updatedEntity = viewModel.ToUpdatedDomainModel(updateEntity);

                    _multinationalOrganisationService.Update(updatedEntity, currentName);
                    returnResult = RedirectToAction("Index");
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                }
            }

            return returnResult;
        }

        /// <summary>
        /// Returns a view for archiving the specified <see cref="MultinationalOrganisation"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="MultinationalOrganisation"/> to archive.</param>
        /// <returns>Confirmation view to archive the specified <see cref="MultinationalOrganisation"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archive(int id)
        {
            var archivedEntity = _multinationalOrganisationService.Get(id);
            return View(new MultinationalOrganisationItemViewModel(archivedEntity));
        }

        /// <summary>
        /// Archives the supplied <see cref="MultinationalOrganisation"/>.
        /// </summary>
        /// <param name="model"><see cref="MultinationalOrganisation"/> to archive.</param>
        /// <returns>Redirect to <see cref="Index"/> on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(MultinationalOrganisationItemViewModel model)
        {
            var archivedEntity = _multinationalOrganisationService.Get(model.Id);
            _multinationalOrganisationService.Archive(archivedEntity);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Gets a list of all archived <see cref="MultinationalOrganisation"/> entities.
        /// </summary>
        /// <returns>View containing all of the archived <see cref="MultinationalOrganisation"/> entities.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archived()
        {
            var archivedEntities = _multinationalOrganisationService
                .GetAllArchived()
                .ToList()
                .Select(multinationalOrganisation => new MultinationalOrganisationItemViewModel(multinationalOrganisation));

            return View(archivedEntities);
        }

        /// <summary>
        /// Reinstate an existing <see cref="MultinationalOrganisation"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="MultinationalOrganisation"/> to reinstate.</param>
        /// <returns>Confirmation view to reinstate the <see cref="MultinationalOrganisation"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Reinstate(int id)
        {
            var archivedMultinationalOrganisation = _multinationalOrganisationService.Get(id, true);
            return View(new MultinationalOrganisationItemViewModel(archivedMultinationalOrganisation));
        }

        /// <summary>
        /// Processes a request to reinstate a <see cref="MultinationalOrganisation"/>.
        /// </summary>
        /// <param name="model">Details of the <see cref="MultinationalOrganisation"/> to reinstate.</param>
        /// <returns>Redirect to <see cref="Archived"/> on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(MultinationalOrganisationItemViewModel model)
        {
            var archivedMultinationalOrganisation = _multinationalOrganisationService.Get(model.Id, true);
            _multinationalOrganisationService.Archive(archivedMultinationalOrganisation, false);

            return RedirectToAction("Archived");
        }
    }
}
