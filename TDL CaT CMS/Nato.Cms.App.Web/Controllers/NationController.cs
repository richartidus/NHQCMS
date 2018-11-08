using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.Nations;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for the management of <see cref="Nation"/>s.
    /// </summary>
    public class NationController : CmsController
    {
        /// <summary>
        /// Builder for building <see cref="NationItemViewModel"/> objects.
        /// </summary>
        private readonly NationItemViewModelBuilder _nationItemViewModelBuilder;

        /// <summary>
        /// Builder for building <see cref="Nation"/> objects.
        /// </summary>
        private readonly NationDomainModelBuilder _nationDomainModelBuilder;

        /// <summary>
        /// Service for interacting with <see cref="Nation"/> entities.
        /// </summary>
        private readonly INationService _nationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="NationController"/> class.
        /// </summary>
        /// <param name="logger">Logger to log information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="nationService">Service for interaction with <see cref="Nation"/> entities.</param>
        public NationController(
            ILogger logger,
            UnitOfWork unitOfWork,
            INationService nationService)
            : base(logger, unitOfWork)
        {
            _nationItemViewModelBuilder = new NationItemViewModelBuilder(unitOfWork);
            _nationDomainModelBuilder = new NationDomainModelBuilder(unitOfWork);
            _nationService = nationService
                ?? throw new ArgumentNullException(nameof(nationService), "Cannot be null.");
        }

        /// <summary>
        /// Default action.
        /// </summary>
        /// <returns>Returns view with all nations</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var nations = _nationService.GetAll()
                .ToList()
                .Select(nation => _nationItemViewModelBuilder.WithDomainModel(nation).Build())
                .OrderBy(nation => nation.Name)
                .AsEnumerable();

            var viewModel = new NationViewModel(nations)
            {
                IsSuperUser = GetCurrentUser().SuperUser
            };

            return View("Index", viewModel);
        }

        /// <summary>
        /// Returns view with a form to create a new nation.
        /// </summary>
        /// <returns>View with a new nation form.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult New()
        {
            return View("New", _nationItemViewModelBuilder.Build());
        }

        /// <summary>
        /// Returns a view for reinstating a <see cref="Nation"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="Nation"/> to reinstate. </param>
        /// <returns>View for reinstating a <see cref="Nation"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Reinstate(int id)
        {
            var nationToReinstate = _nationService.Get(id, true);

            return View(_nationItemViewModelBuilder.WithDomainModel(nationToReinstate).Build());
        }

        /// <summary>
        /// Processes a request to reinstate a <see cref="Nation"/>.
        /// </summary>
        /// <param name="viewModel">View model containing details to reinstate a <see cref="Nation"/>.</param>
        /// <returns>Redirect to archived success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(NationItemViewModel viewModel)
        {
            var nationToReinstate = _nationService.Get(viewModel.Id, true);
            _nationService.Archive(nationToReinstate, false);

            return RedirectToAction("Archived");
        }

        /// <summary>
        /// Action for creating a new object of type <see cref="TEntity"/> in the data store
        /// </summary>
        /// <param name="viewModel">Model containing details of new entity</param>
        /// <returns>Action result</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")] NationItemViewModel viewModel)
        {
            var returnResult = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    _nationService.Create(_nationDomainModelBuilder.WithViewModel(viewModel).Build());
                    returnResult = RedirectToAction("Index");
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                    returnResult = View("New", _nationItemViewModelBuilder.WithViewModel(viewModel).Build());
                }
            }
            else
            {
                returnResult = View("New", _nationItemViewModelBuilder.WithViewModel(viewModel).Build());
            }

            return returnResult;
        }

        /// <summary>
        /// Returns a view for updating a <see cref="Nation"/>
        /// </summary>
        /// <param name="id">Id of the entity to update</param>
        /// <returns>View for updating a <see cref="Nation"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Update(int id)
        {
            var entity = _nationService.Get(id);
            var model = _nationItemViewModelBuilder.WithDomainModel(entity).Build();

            return View(model);
        }

        /// <summary>
        /// Updates an entity matching the id of the supplied view model with the new values supplied in the model
        /// </summary>
        /// <param name="viewModel">Model with updated values</param>
        /// <returns>Action result appropriate to the result of the action</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Update(NationItemViewModel viewModel)
        {
            var returnResult = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var nationToUpdate = _nationService.Get(viewModel.Id);
                    var currentName = nationToUpdate.Name;

                    var updatedNation = _nationDomainModelBuilder
                        .WithViewModel(viewModel)
                        .WithDomainModel(nationToUpdate)
                        .Build();

                    _nationService.Update(updatedNation, currentName);
                    returnResult = RedirectToAction("Index");
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                    returnResult = View("Update", _nationItemViewModelBuilder.WithViewModel(viewModel).Build());
                }
            }
            else
            {
                returnResult = View("Update", _nationItemViewModelBuilder.WithViewModel(viewModel).Build());
            }

            return returnResult;
        }

        /// <summary>
        /// Retrieves the view for archiving a <see cref="Nation"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="Nation"/> to archive.</param>
        /// <returns>View for archiving a <see cref="Nation"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archive(int id)
        {
            var entity = _nationService.Get(id);
            var model = _nationItemViewModelBuilder.WithDomainModel(entity).Build();

            return View(model);
        }

        /// <summary>
        /// Processes a request to archive a <see cref="Nation"/>.
        /// </summary>
        /// <param name="model">Model containing details of the <see cref="Nation"/> to archive.</param>
        /// <returns>Redirect to Index on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(NationItemViewModel model)
        {
            if (ModelState.IsValid)
            {
                var entity = _nationService.Get(model.Id);
                _nationService.ArchiveNation(entity);
            }

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Retrieve the view for viewing archived <see cref="Nation"/> entities.
        /// </summary>
        /// <returns>View for viewing archived <see cref="Nation"/> entities.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archived()
        {
            var archivedNations = _nationService.GetArchivedEntities();
            var models = archivedNations.Select(nation =>
                _nationItemViewModelBuilder.WithDomainModel(nation).Build());

            return View(models);
        }
    }
}
