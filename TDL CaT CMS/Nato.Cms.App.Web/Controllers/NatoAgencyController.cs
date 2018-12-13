using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.NatoAgencies;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Handles requests from views for the NATO Agency object
    /// </summary>
    public class NatoAgencyController : CmsController
    {
        /// <summary>
        /// Service for interaction with <see cref="NatoAgency"/> entities.
        /// </summary>
        private readonly NatoAgencyService _natoAgencyService;

        /// <summary>
        /// Builder for <see cref="NatoAgencyItemViewModel"/> entities.
        /// </summary>
        private readonly NatoAgencyViewModelBuilder _viewModelBuilder;

        /// <summary>
        /// Builder for <see cref="NatoAgency"/> entities.
        /// </summary>
        private readonly NatoAgencyDomainModelBuilder _domainModelBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoAgencyController"/> class.
        /// </summary>
        /// <param name="logger">Logger for logging information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public NatoAgencyController(ILogger logger, UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _natoAgencyService = new NatoAgencyService(unitOfWork);
            _viewModelBuilder = new NatoAgencyViewModelBuilder(unitOfWork);
            _domainModelBuilder = new NatoAgencyDomainModelBuilder(unitOfWork);
        }

        /// <summary>
        /// Returns view with all the <see cref="NatoAgency"/> entities currently stored.
        /// </summary>
        /// <returns>View containing <see cref="NatoAgency"/> entities.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var agencies = _natoAgencyService.GetAll()
                .ToList()
                .Select(agency => _viewModelBuilder.WithDomainModel(agency).Build());

            var viewModel = new NatoAgencyViewModel(agencies)
            {
                IsSuperUser = GetCurrentUser().SuperUser
            };

            return View(viewModel);
        }

        /// <summary>
        /// Gets the view for updating a <see cref="NatoAgency"/> entity.
        /// </summary>
        /// <param name="id">Id of the <see cref="NatoAgency"/> entity to update.</param>
        /// <returns>View for updating a <see cref="NatoAgency"/> entity.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Update(int id)
        {
            var domainModel = _natoAgencyService.Get(id);
            var updateViewModel = _viewModelBuilder.WithDomainModel(domainModel).Build();

            return View(updateViewModel);
        }

        /// <summary>
        /// Processes a request to update a <see cref="NatoAgency"/>.
        /// </summary>
        /// <param name="viewModel"><see cref="NatoAgency"/> to update.</param>
        /// <returns>Redirect to index on success, view with errors on failure.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Update(NatoAgencyItemViewModel viewModel)
        {
            ActionResult result = View(_viewModelBuilder.WithViewModel(viewModel).Build());

            if (ModelState.IsValid)
            {
                try
                {
                    var domainModelToUpdate = _natoAgencyService.Get(viewModel.Id);
                    var updatedDomainModel = _domainModelBuilder
                        .WithDomainModel(domainModelToUpdate)
                        .WithViewModel(viewModel)
                        .Build();

                    _natoAgencyService.Save(updatedDomainModel);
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
        /// Returns view to create a new <see cref="NatoAgency"/>.
        /// </summary>
        /// <returns>View for creating a new <see cref="NatoAgency"/> entity.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult New()
        {
            return View(_viewModelBuilder.Build());
        }

        /// <summary>
        /// Processes a request to create a new <see cref="NatoAgency"/>.
        /// </summary>
        /// <param name="viewModel">Details to create the new <see cref="NatoAgency"/> from.</param>
        /// <returns>Redirect to index on success, view with errors on failure.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult New(NatoAgencyItemViewModel viewModel)
        {
            ActionResult result = View(_viewModelBuilder.WithViewModel(viewModel).Build());

            if (ModelState.IsValid)
            {
                try
                {
                    var domainModel = _domainModelBuilder.WithViewModel(viewModel).Build();
                    _natoAgencyService.Save(domainModel);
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
        /// Return view for archiving a <see cref="NatoAgency"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="NatoAgency"/> to archive.</param>
        /// <returns>View for archiving a <see cref="NatoAgency"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archive(int id)
        {
            var unarchivedNatoAgency = _natoAgencyService.Get(id);
            var model = _viewModelBuilder.WithDomainModel(unarchivedNatoAgency).Build();

            return View(model);
        }

        /// <summary>
        /// Processes a request to archive a <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <param name="model">Details of the symbol to archive.</param>
        /// <returns>Redirect to Index on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(NatoAgencyItemViewModel model)
        {
            var agency = _natoAgencyService.Get(model.Id);
            _natoAgencyService.Archive(agency);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Retrieve the view for viewing archived <see cref="NatoAgency"/> entities.
        /// </summary>
        /// <returns>View for viewing archived <see cref="NatoAgency"/> entities.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archived()
        {
            var archivedViewModels = _natoAgencyService
                .GetAllArchived()
                .Select(agency => _viewModelBuilder.WithDomainModel(agency).Build());

            return View(archivedViewModels);
        }

        /// <summary>
        /// Processes a request to reinstate a <see cref="NatoAgency"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="NatoAgency"/> to reinstate.</param>
        /// <returns>Redirect to archived view on success.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Reinstate(int id)
        {
            var natoAgencyToReinstate = _natoAgencyService.Get(id, true);
            var viewModel = _viewModelBuilder.WithDomainModel(natoAgencyToReinstate).Build();

            return View(viewModel);
        }

        /// <summary>
        /// Processes a request to resintate a <see cref="NatoAgency"/>.
        /// </summary>
        /// <param name="natoAgencyViewModel">View model containing details to reinstate a <see cref="NatoAgency"/>.</param>
        /// <returns>Redirect to archived on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(NatoAgencyItemViewModel natoAgencyViewModel)
        {
            var natoAgencyToReinstate = _natoAgencyService.Get(natoAgencyViewModel.Id, true);
            _natoAgencyService.Archive(natoAgencyToReinstate, false);

            return RedirectToAction("Archived");
        }
    }
}
