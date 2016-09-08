using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for managing IMS header logos.
    /// </summary>
    [RequireSuperUser]
    public class ImsHeaderLogoController : CmsController
    {
        /// <summary>
        /// Service to use when working with IMS header logos.
        /// </summary>
        private readonly ImsHeaderLogoService _imsHeaderLogoService;

        /// <summary>
        /// Service to use when working with IMS header logo files.
        /// </summary>
        private readonly IImsHeaderLogoFileService _imsHeaderLogoFileService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsHeaderLogoController"/> class.
        /// </summary>
        /// <param name="logger">Service to write log messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// <param name="imsHeaderLogoService">Service to use when working with IMS header logos.</param>
        public ImsHeaderLogoController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IImsHeaderLogoFileService imsHeaderLogoService)
            : base(logger, unitOfWork)
        {
            _imsHeaderLogoService = new ImsHeaderLogoService(unitOfWork, imsHeaderLogoService);
            _imsHeaderLogoFileService = imsHeaderLogoService;
        }

        /// <summary>
        /// Gets a view containing all IMS header logos to manage.
        /// </summary>
        /// <returns>View containing all header logos.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            return View("Index", GetViewModel());
        }

        /// <summary>
        /// Returns the view for archiving a <see cref="ImsHeaderLogo"/> entity.
        /// </summary>
        /// <param name="id">Id for the <see cref="ImsHeaderLogo"/> to archive.</param>
        /// <returns>View for archiving a <see cref="ImsHeaderLogo"/> </returns>
        [HttpGet]
        public ActionResult Archive(int id)
        {
            var imsHeaderLogo = _imsHeaderLogoService.Get(id);
            var viewModel = new ImsHeaderLogoViewModel(imsHeaderLogo);

            return View(viewModel);
        }

        /// <summary>
        /// Processes a request to archive a <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <param name="viewModel">View model containing details of the logo to archive.</param>
        /// <returns>Redirect to Index on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(ImsHeaderLogoViewModel viewModel)
        {
            var imsHeaderLogo = _imsHeaderLogoService.Get(viewModel.Id);
            _imsHeaderLogoService.Archive(imsHeaderLogo);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Reinstate an existing <see cref="ImsHeaderLogo"/>.
        /// </summary>
        /// <param name="id"><see cref="DataStoreEntityBase.Id"/> of the header logo to reinstate.</param>
        /// <returns>Confirmation view to reinstate a <see cref="ImsHeaderLogo"/>.</returns>
        [HttpGet]
        public ActionResult Reinstate(int id)
        {
            var archivedImsHeaderLogo = _imsHeaderLogoService.Get(id, true);
            return View(new ImsHeaderLogoViewModel(archivedImsHeaderLogo));
        }

        /// <summary>
        /// Processes a request to reinstate a <see cref="ImsHeaderLogo"/>.
        /// </summary>
        /// <param name="viewModel">View model containing details of the <see cref="ImsHeaderLogo"/> to reinstate.</param>
        /// <returns>Redirect to <see cref="Archived"/> on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(ImsHeaderLogoViewModel viewModel)
        {
            var archivedImsHeaderLogo = _imsHeaderLogoService.Get(viewModel.Id, true);
            _imsHeaderLogoService.Archive(archivedImsHeaderLogo, false);

            return RedirectToAction("Archived");
        }

        /// <summary>
        /// Gets a form to create a new IMS header logo.
        /// </summary>
        /// <returns>View containing the New form.</returns>
        [HttpGet]
        public ActionResult New()
        {
            var viewModel = new ImsHeaderLogoViewModel();
            ImsHeaderLogoViewModel.PopulateCommonFields(viewModel, UnitOfWork);

            return View("New", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new IMS header logo.
        /// </summary>
        /// <param name="submittedModel">Data submitted for the new logo.</param>
        /// <returns>Redirect to Index on success, otherwise form with validation results.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New(
            [Bind(Include = "DisplayName,ImsDocumentTypeId,HeaderLogoFile")] ImsHeaderLogoViewModel submittedModel)
        {
            var result = default(ActionResult);

            try
            {
                if (!ModelState.IsValid)
                {
                    throw new ModelStateException();
                }

                _imsHeaderLogoFileService.CreateImsHeaderLogo(
                    submittedModel.ConvertToDomainModel(UnitOfWork),
                    submittedModel.HeaderLogoFile.InputStream);
                result = RedirectToAction("Index");
            }
            catch (Exception exception)
            {
                HandleImsHeaderLogoActionException(exception);

                ImsHeaderLogoViewModel.PopulateCommonFields(submittedModel, UnitOfWork);
                result = View("New", submittedModel);
            }

            return result;
        }

        /// <summary>
        /// Gets a list of all archived <see cref="ImsHeaderLogo"/> entities.
        /// </summary>
        /// <returns>View containging archived <see cref="ImsHeaderLogo"/>.</returns>
        [HttpGet]
        public ActionResult Archived()
        {
            var archivedHeaderLogos = _imsHeaderLogoService
                .GetArchivedEntities();

            var viewModels = ImsHeaderLogoViewModel.ConvertToViewModels(archivedHeaderLogos);

            return View(viewModels);
        }

        /// <summary>
        /// Handles exceptions thrown when performing an ImsHeaderLogo form action.
        /// Adds appropriate error message to ModelState.
        /// </summary>
        /// <param name="exceptionThrown">The exception that was thrown.</param>
        private void HandleImsHeaderLogoActionException(Exception exceptionThrown)
        {
            if (exceptionThrown is ImsHeaderLogoImageException)
            {
                AddErrorToModelState<ImsHeaderLogoViewModel>(
                    viewModel => viewModel.HeaderLogoFile,
                    exceptionThrown.Message);
            }
            else if (exceptionThrown is NotUniqueException)
            {
                AddErrorToModelState<ImsHeaderLogoViewModel>(
                    viewModel => viewModel.DisplayName,
                    "The display name is not unique.");
            }

            // Don't handle ModelStateException. Errors are already added for ModelState by MVC.
            else if (!(exceptionThrown is ModelStateException))
            {
                // Unknown exception, log it and show generic error message.
                LogExceptionAndAddToModelStateError(exceptionThrown);
            }
        }

        /// <summary>
        /// Builds a View Model for the Index page
        /// </summary>
        private IEnumerable<ImsHeaderLogoViewModel> GetViewModel()
        {
            var viewModels = ImsHeaderLogoViewModel.ConvertToViewModels(GetRepository<ImsHeaderLogo>().Get());

            return viewModels;
        }
    }
}
