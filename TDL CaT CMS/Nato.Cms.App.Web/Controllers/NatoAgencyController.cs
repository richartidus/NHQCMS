using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.NatoAgencies;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Handles requests from views for the NATO Agency object
    /// </summary>
    [RequireSuperUser]
    public class NatoAgencyController : CmsController
    {
        /// <summary>
        /// Service for interaction with <see cref="NatoAgency"/> entities.
        /// </summary>
        private readonly NatoAgencyService _natoAgencyService;

        /// <summary>
        /// Builder for <see cref="NatoAgencyViewModel"/> entities.
        /// </summary>
        private readonly NatoAgencyViewModelBuilder _viewModelBuilder;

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
        }

        /// <summary>
        /// Gets the repository for interaction with <see cref="NatoAgency"/> entities.
        /// </summary>
        private GenericRepository<NatoAgency> AgencyRepository => UnitOfWork.GetRepository<NatoAgency>();

        /// <summary>
        /// Gets the repository for interaction with <see cref="DocumentOwner"/> entities.
        /// </summary>
        private GenericRepository<DocumentOwner> DocumentOwnerRepository => UnitOfWork.GetRepository<DocumentOwner>();

        /// <summary>
        /// Returns view with all the <see cref="NatoAgency"/> entities currently stored.
        /// </summary>
        /// <returns>View containing <see cref="NatoAgency"/> entities.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var agencies = AgencyRepository.Get()
                .Select(agency => _viewModelBuilder.WithDomainModel(agency).Build());

            return View(agencies);
        }

        /// <summary>
        /// Gets the view for updating a <see cref="NatoAgency"/> entity.
        /// </summary>
        /// <param name="id">Id of the <see cref="NatoAgency"/> entity to update.</param>
        /// <returns>View for updating a <see cref="NatoAgency"/> entity.</returns>
        [HttpGet]
        public ActionResult Update(int id)
        {
            var domainModel = _natoAgencyService.Get(id);
            var updateViewModel = _viewModelBuilder.WithDomainModel(domainModel).Build();

            return View(updateViewModel);
        }

        /// <summary>
        /// Updates NATO agency
        /// </summary>
        /// <param name="model">Agency to update</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(NatoAgencyViewModel model)
        {
            ActionResult view;

            if (ModelState.IsValid)
            {
                try
                {
                    var body = DocumentOwnerRepository.Get<NatoBody>(model.SeniorBodyId);
                    var domainModel = new NatoAgency(model.Name, body, model.Id);
                    AgencyRepository.Save(domainModel);
                    view = RedirectToActionPermanent("Index");
                }
                catch (Exception exception)
                {
                    view = View(model);
                    ModelState.AddModelError(string.Empty, exception.Message);
                }
            }
            else
            {
                view = View(model);
            }

            return view;
        }

        /// <summary>
        /// Returns view to create a new <see cref="NatoAgency"/>.
        /// </summary>
        /// <returns>View for creating a new <see cref="NatoAgency"/> entity.</returns>
        [HttpGet]
        public ActionResult New()
        {
            return View(_viewModelBuilder.Build());
        }

        /// <summary>
        /// Creates the new agency in the sytem
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New(NatoAgencyViewModel model)
        {
            ActionResult view;

            if (ModelState.IsValid)
            {
                try
                {
                    var natoBody = DocumentOwnerRepository.Get<NatoBody>(model.SeniorBodyId);
                    var agency = new NatoAgency(model.Name, natoBody);
                    AgencyRepository.Save(agency);
                    view = RedirectToActionPermanent("Index");
                }
                catch (Exception exception)
                {
                    view = View(model);
                    ModelState.AddModelError(string.Empty, exception.Message);
                }
            }
            else
            {
                view = View(model);
            }

            return view;
        }

        /// <summary>
        /// Return view for archiving a <see cref="NatoAgency"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="NatoAgency"/> to archive.</param>
        /// <returns>View for archiving a <see cref="NatoAgency"/>.</returns>
        [HttpGet]
        public ActionResult Archive(int id)
        {
            var unarchivedNatoAgency = _natoAgencyService.Get(id);
            _natoAgencyService.Archive(unarchivedNatoAgency);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Processes a request to archive a <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <param name="model">Details of the symbol to archive.</param>
        /// <returns>Redirect to Index on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(NatoAgencyViewModel model)
        {
            var agency = AgencyRepository.Get(model.Id);
            _natoAgencyService.Archive(agency);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Retrieve the view for viewing archived <see cref="NatoAgency"/> entities.
        /// </summary>
        /// <returns>View for viewing archived <see cref="NatoAgency"/> entities.</returns>
        [HttpGet]
        public ActionResult Archived()
        {
            var archivedViewModels = _natoAgencyService
                .GetArchivedEntities()
                .Select(agency => _viewModelBuilder.WithDomainModel(agency).Build());

            return View(archivedViewModels);
        }

        /// <summary>
        /// Processes a request to reinstate a <see cref="NatoAgency"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="NatoAgency"/> to reinstate.</param>
        /// <returns>Redirect to archived view on success.</returns>
        [HttpGet]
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
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(NatoAgencyViewModel natoAgencyViewModel)
        {
            var natoAgencyToReinstate = _natoAgencyService.Get(natoAgencyViewModel.Id, true);
            _natoAgencyService.Archive(natoAgencyToReinstate, false);

            return RedirectToAction("Archived");
        }
    }
}
