using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Releasability actions
    /// </summary>
    public class ReleasabilityController : CmsController
    {
        /// <summary>
        /// Service for interacting with <see cref="Releasability"/> entities.
        /// </summary>
        private readonly IReleasabilityService _releasabilityService;

        /// <summary>
        /// Builder for constructing <see cref="ReleasabilityItemViewModel"/>s.
        /// </summary>
        private readonly ReleasabilityViewModelBuilder _releasabilityViewModelBuilder;

        /// <summary>
        /// Builder for constructing <see cref="Releasability"/> models.
        /// </summary>
        private readonly ReleasabilityDomainModelBuilder _releasabilityDomainModelBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityController"/> class.
        /// </summary>
        /// <param name="logger">Logger for logging information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="releasabilityService">Service for interacting with <see cref="Releasability"/> entities.</param>
        /// <param name="releasabilityViewModelBuilder">Builder for constructing <see cref="ReleasabilityItemViewModel"/>s.</param>
        /// <param name="releasabilityDomainModelBuilder">Builder for constructing <see cref="Releasability"/> models.</param>
        public ReleasabilityController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IReleasabilityService releasabilityService,
            ReleasabilityViewModelBuilder releasabilityViewModelBuilder,
            ReleasabilityDomainModelBuilder releasabilityDomainModelBuilder)
            : base(logger, unitOfWork)
        {
            _releasabilityService = releasabilityService ?? throw new ArgumentNullException(nameof(releasabilityService));
            _releasabilityViewModelBuilder = releasabilityViewModelBuilder ?? throw new ArgumentNullException(nameof(releasabilityViewModelBuilder));
            _releasabilityDomainModelBuilder = releasabilityDomainModelBuilder ?? throw new ArgumentNullException(nameof(releasabilityDomainModelBuilder));
        }

        /// <summary>
        /// Gets the Index view.
        /// </summary>
        /// <returns>View containing the Index page.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var releasabilities = _releasabilityService
                .GetSelectableReleasabilities()
                .ToList()
                .Select(
                    releasability => _releasabilityViewModelBuilder
                        .WithDomainModel(releasability)
                        .Build())
                .OrderBy(releasability => releasability.Name);

            var viewModel = new ReleasabilityViewModel(releasabilities)
            {
                IsSuperUser = GetCurrentUser().SuperUser
            };

            return View("Index", viewModel);
        }

        /// <summary>
        /// Gets the New view.
        /// </summary>
        /// <returns>View containing the New page.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult New()
        {
            var viewModel = _releasabilityViewModelBuilder.Build();

            return View("New", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="Releasability"/> entity.
        /// </summary>
        /// <param name="viewModel">View model containing details for the new <see cref="Releasability"/>.</param>
        /// <returns>Redirect to Index on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult New(ReleasabilityItemViewModel viewModel)
        {
            var rebuiltModel = _releasabilityViewModelBuilder
                .WithViewModel(viewModel)
                .Build();
            ActionResult result = View(rebuiltModel);

            if (ModelState.IsValid)
            {
                var domainModel = _releasabilityDomainModelBuilder
                    .WithViewModel(viewModel)
                    .Build();
                try
                {
                    _releasabilityService.Save(domainModel);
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
        /// Retrieves the view for updating a <see cref="Releasability"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="Releasability"/> to update.</param>
        /// <returns>The view for updating a <see cref="Releasability"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Update(int id)
        {
            var releasabilityToUpdate = _releasabilityService.Get(id);
            var viewModel = _releasabilityViewModelBuilder
                .WithDomainModel(releasabilityToUpdate)
                .Build();

            return View(viewModel);
        }

        /// <summary>
        /// Updates the Releasability within the database
        /// </summary>
        /// <param name="viewModel">View model the form will bind to</param>
        /// <returns>Redirect to index on success, view with errors otherwise</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Update(ReleasabilityItemViewModel viewModel)
        {
            var releasabilityToUpdate = _releasabilityService.Get(viewModel.Id);
            var rebuiltModel = _releasabilityViewModelBuilder
                .WithDomainModel(releasabilityToUpdate)
                .WithViewModel(viewModel)
                .Build();
            ActionResult returnView = View(rebuiltModel);

            if (ModelState.IsValid)
            {
                try
                {
                    var releasability = _releasabilityDomainModelBuilder
                        .WithViewModel(rebuiltModel)
                        .WithDomainModel(releasabilityToUpdate)
                        .Build();

                    _releasabilityService.Save(releasability);

                    returnView = RedirectToAction("Index");
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                }
            }

            return returnView;
        }

        /// <summary>
        /// Return the view for showing all archived <see cref="Releasability"/> entities.
        /// </summary>
        /// <returns>View for showing all archived <see cref="Releasability"/> entities.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archived()
        {
            var archivedReleasabilities = _releasabilityService.GetArchivedEntities()
                .Select(releasability => _releasabilityViewModelBuilder
                    .WithDomainModel(releasability)
                    .Build());

            return View(archivedReleasabilities);
        }

        /// <summary>
        /// Gets a view for archiving a <see cref="Releasability"/> entity.
        /// </summary>
        /// <param name="id">Id of the <see cref="Releasability"/> entity to archive.</param>
        /// <returns>View for archiving a <see cref="Releasability"/> entity.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archive(int id)
        {
            var unarchivedReleasability = _releasabilityService.Get(id);
            var viewModel = _releasabilityViewModelBuilder
                .WithDomainModel(unarchivedReleasability)
                .Build();

            return View(viewModel);
        }

        /// <summary>
        /// Processes a request to archive a <see cref="Releasability"/>.
        /// </summary>
        /// <param name="viewModel">View model containing details of the <see cref="Releasability"/> to archive.</param>
        /// <returns>Redirects to Index on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(ReleasabilityItemViewModel viewModel)
        {
            var entity = _releasabilityService.Get(viewModel.Id);
            _releasabilityService.Archive(entity, true);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Return the view for reinstating a <see cref="Releasability"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="Releasability"/> to reinstate.</param>
        /// <returns>View for reinstating a <see cref="Releasability"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Reinstate(int id)
        {
            var releasabilityToReinstate = _releasabilityService.Get(id, true);
            var viewModel = _releasabilityViewModelBuilder
                .WithDomainModel(releasabilityToReinstate)
                .Build();

            return View(viewModel);
        }

        /// <summary>
        /// Processes a request to reinstate a <see cref="Releasability"/>.
        /// </summary>
        /// <param name="viewModel">View model containing details of the <see cref="Releasability"/> to update.</param>
        /// <returns>Redirect to Archived on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(ReleasabilityItemViewModel viewModel)
        {
            var releasabilityToReinstate = _releasabilityService.Get(viewModel.Id, true);
           _releasabilityService.Archive(releasabilityToReinstate, false);

            return RedirectToAction(nameof(Archived));
        }
    }
}
