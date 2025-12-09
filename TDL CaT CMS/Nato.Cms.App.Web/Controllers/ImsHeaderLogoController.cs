using System.Linq;
using System.Web.Mvc;
using System.Web.UI;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.ImsHeaderLogos;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for managing IMS header logos.
    /// </summary>
    [RequireSuperUserOrIsNatoSupportStaff]
    [OutputCache(Location = OutputCacheLocation.None)]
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
        /// Builder for <see cref="ImsHeaderLogoViewModelBase"/> objects.
        /// </summary>
        private readonly ImsHeaderLogoViewModelBuilder _imsHeaderLogoViewModelBuilder;

        /// <summary>
        /// Builder for <see cref="ImsHeaderLogo"/> objects.
        /// </summary>
        private readonly ImsHeaderLogoDomainModelBuilder _imsHeaderLogoDomainBuilder;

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
            _imsHeaderLogoViewModelBuilder = new ImsHeaderLogoViewModelBuilder(unitOfWork);
            _imsHeaderLogoDomainBuilder = new ImsHeaderLogoDomainModelBuilder(unitOfWork);
        }

        /*
        /// <summary>
        /// Gets a view containing all IMS header logos to manage.
        /// </summary>
        /// <returns>View containing all header logos.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var headerLogos = GetRepository<ImsHeaderLogo>()
                .Get()
                .Select(logo => _imsHeaderLogoViewModelBuilder
                    .WithDomainModel(logo)
                    .Build<ImsHeaderLogoItemViewModel>());

            var viewModel = new ImsHeaderLogoViewModel(headerLogos)
            {
                IsSuperUser = GetCurrentUser().SuperUser
            };

            return View("Index", viewModel);
        }
        */
        /*
        /// <summary>
        /// Returns the view for archiving a <see cref="ImsHeaderLogo"/> entity.
        /// </summary>
        /// <param name="id">Id for the <see cref="ImsHeaderLogo"/> to archive.</param>
        /// <returns>View for archiving a <see cref="ImsHeaderLogo"/> </returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archive(int id)
        {
            var imsHeaderLogo = _imsHeaderLogoService.Get(id);
            var viewModel = _imsHeaderLogoViewModelBuilder
                .WithDomainModel(imsHeaderLogo)
                .Build<ImsHeaderLogoItemViewModel>();

            return View(viewModel);
        }
        */
        /*
        /// <summary>
        /// Processes a request to archive a <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <param name="viewModel">View model containing details of the logo to archive.</param>
        /// <returns>Redirect to Index on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(ImsHeaderLogoItemViewModel viewModel)
        {
            var imsHeaderLogo = _imsHeaderLogoService.Get(viewModel.Id);
            _imsHeaderLogoService.Archive(imsHeaderLogo);

            return RedirectToAction("Index");
        }
        */
        /*
        /// <summary>
        /// Reinstate an existing <see cref="ImsHeaderLogo"/>.
        /// </summary>
        /// <param name="id"><see cref="DataStoreEntityBase.Id"/> of the header logo to reinstate.</param>
        /// <returns>Confirmation view to reinstate a <see cref="ImsHeaderLogo"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Reinstate(int id)
        {
            var archivedImsHeaderLogo = _imsHeaderLogoService.Get(id, true);
            var viewModel = _imsHeaderLogoViewModelBuilder
                .WithDomainModel(archivedImsHeaderLogo)
                .Build<ImsHeaderLogoItemViewModel>();

            return View(viewModel);
        }
        */
        /*
        /// <summary>
        /// Processes a request to reinstate a <see cref="ImsHeaderLogo"/>.
        /// </summary>
        /// <param name="viewModel">View model containing details of the <see cref="ImsHeaderLogo"/> to reinstate.</param>
        /// <returns>Redirect to <see cref="Archived"/> on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(ImsHeaderLogoItemViewModel viewModel)
        {
            var archivedImsHeaderLogo = _imsHeaderLogoService.Get(viewModel.Id, true);
            _imsHeaderLogoService.Archive(archivedImsHeaderLogo, false);

            return RedirectToAction("Archived");
        }
        */
        /*
        /// <summary>
        /// Gets a form to create a new IMS header logo.
        /// </summary>
        /// <returns>View containing the New form.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult New()
        {
            var viewModel = _imsHeaderLogoViewModelBuilder.Build<ImsHeaderLogoItemViewModel>();
            return View("New", viewModel);
        }
        */
        /*
        /// <summary>
        /// Processes a request to create a new IMS header logo.
        /// </summary>
        /// <param name="submittedModel">Data submitted for the new logo.</param>
        /// <returns>Redirect to Index on success, otherwise form with validation results.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult New(
            [Bind(Include = "DisplayName,ImsDocumentTypeId,DraftHeader,HeaderLogoFile")] ImsHeaderLogoItemViewModel submittedModel)
        {
            var viewModel = _imsHeaderLogoViewModelBuilder
                .WithViewModel(submittedModel)
                .Build<ImsHeaderLogoItemViewModel>();
            ActionResult result = View("New", viewModel);

            if (ModelState.IsValid)
            {
                try
                {
                    var domainModel = _imsHeaderLogoDomainBuilder.WithViewModel(submittedModel).Build();
                    _imsHeaderLogoService.Create(domainModel, submittedModel.HeaderLogoFile.InputStream);
                    result = RedirectToAction("Index");
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                }
                catch (ImsHeaderLogoImageException exception)
                {
                    HandleImsHeaderLogoException(exception);
                }
            }

            return result;
        }
        */
        /*
        /// <summary>
        /// Gets a list of all archived <see cref="ImsHeaderLogo"/> entities.
        /// </summary>
        /// <returns>View containging archived <see cref="ImsHeaderLogo"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archived()
        {
            var archivedHeaderLogos = _imsHeaderLogoService
                .GetAllArchived()
                .Select(headerLogo => _imsHeaderLogoViewModelBuilder.WithDomainModel(headerLogo).Build<ImsHeaderLogoItemViewModel>());

            return View(archivedHeaderLogos);
        }
        */
        /*
        /// <summary>
        /// Gets the view to update an <see cref="ImsHeaderLogo"/>.
        /// </summary>
        /// <param name="id">Database ID of the <see cref="ImsHeaderLogo"/> to update.</param>
        /// <returns>View to update an <see cref="ImsHeaderLogo"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Update(int id)
        {
            var imsHeader = _imsHeaderLogoService.Get(id);
            var updateViewModel = _imsHeaderLogoViewModelBuilder
                .WithDomainModel(imsHeader)
                .Build<UpdateImsHeaderLogoViewModel>();

            return View(updateViewModel);
        }
        */
        /*
        /// <summary>
        /// Processes a request to update an <see cref="ImsHeaderLogo"/>.
        /// </summary>
        /// <param name="viewModel">View model to update the <see cref="ImsHeaderLogo"/> with.</param>
        /// <returns>Redirect to index on success, view with errors on failure.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Update(UpdateImsHeaderLogoViewModel viewModel)
        {
            ActionResult result = View(_imsHeaderLogoViewModelBuilder
                .WithViewModel(viewModel)
                .Build<UpdateImsHeaderLogoViewModel>());

            if (ModelState.IsValid)
            {
                var domainModelToUpdate = _imsHeaderLogoService.Get(viewModel.Id);
                var domainModel = _imsHeaderLogoDomainBuilder
                    .WithViewModel(viewModel)
                    .WithDomainModel(domainModelToUpdate)
                    .Build();
                try
                {
                    _imsHeaderLogoService.Update(domainModel, viewModel.HeaderLogoFile?.InputStream);
                    result = RedirectToAction("Index");
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                }
                catch (ImsHeaderLogoImageException exception)
                {
                    HandleImsHeaderLogoException(exception);
                }
            }

            return result;
        }
        */

        /// <summary>
        /// Handles exceptions thrown when performing an ImsHeaderLogo form action.
        /// Adds appropriate error message to ModelState.
        /// </summary>
        /// <param name="exceptionThrown">The exception that was thrown.</param>
        private void HandleImsHeaderLogoException(ImsHeaderLogoImageException exceptionThrown)
        {
                AddErrorToModelState<ImsHeaderLogoItemViewModel>(
                    viewModel => viewModel.HeaderLogoFile,
                    exceptionThrown.Message);
        }
    }
}
