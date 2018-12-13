using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.NatoBodies;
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
    /// Controller used for managing partcipating entities
    /// </summary>
    public class NatoBodyController : CmsController
    {
        /// <summary>
        /// Service for interacting with <see cref="NatoBody"/> entities.
        /// </summary>
        private readonly NatoBodyService _natoBodyService;

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoBodyController"/> class.
        /// </summary>
        /// <param name="logger">Logger for logging information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        /// <param name="permissionChecker">Permission Checker.</param>
        public NatoBodyController(
            ILogger logger,
            UnitOfWork unitOfWork,
            ISharePointWebService sharePointWebService,
            PermissionChecker permissionChecker)
            : base(logger, unitOfWork)
        {
            _natoBodyService = new NatoBodyService(unitOfWork, sharePointWebService, permissionChecker);
        }

        /// <summary>
        /// Returns view for managing all Nato bodies
        /// </summary>
        /// <returns>Returns view with all </returns>
        [HttpGet]
        public ActionResult Index()
        {
            var natoBodies = _natoBodyService.GetAll()
                .ToList()
                .Select(natoBody => new NatoBodyItemViewModel(natoBody));

            var viewModel = new NatoBodyViewModel(natoBodies)
            {
                IsSuperUser = GetCurrentUser().SuperUser
            };

            return View(viewModel);
        }

        /// <summary>
        /// Returns a view for setting
        /// </summary>
        /// <returns>View for creating new </returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult New()
        {
            return View(new NatoBodyItemViewModel());
        }

        /// <summary>
        /// Creates a new NATO body based on the view model supplied
        /// </summary>
        /// <param name="viewModel">NATO body to create</param>
        /// <returns>View depending on action result</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")] NatoBodyItemViewModel viewModel)
        {
            ActionResult result = View(viewModel);

            if (ModelState.IsValid)
            {
                try
                {
                    _natoBodyService.Create(viewModel.ToDomainModel());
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
        /// Returns a view for editing a NATO body matching the specified id.
        /// </summary>
        /// <param name="id">Id of the <see cref="NatoBody"/> to update.</param>
        /// <returns>Page showing the success of the update operation.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Update(int id)
        {
            var natoBody = _natoBodyService.Get(id);
            return View(new NatoBodyItemViewModel(natoBody));
        }

        /// <summary>
        /// Carries out an update action with the supplied model
        /// </summary>
        /// <param name="viewModel">Model to update</param>
        /// <returns>Depending on success a different action result</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Update(NatoBodyItemViewModel viewModel)
        {
            ActionResult returnResult = View(viewModel);

            if (ModelState.IsValid)
            {
                try
                {
                    var natoBodyToUpdate = _natoBodyService.Get(viewModel.Id);
                    var currentName = natoBodyToUpdate.Name;

                    var updatedNatoBody = viewModel.ToUpdatedDomainModel(natoBodyToUpdate);

                    _natoBodyService.Update(updatedNatoBody, currentName);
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
        /// Returns a view for archiving the specified <see cref="NatoBody"/>.
        /// </summary>
        /// <param name="id">Id of the NATO body to archive.</param>
        /// <returns>Confirmation view to archive the specified <see cref="NatoBody"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archive(int id)
        {
            var unarchivedNatoBody = _natoBodyService.Get(id);
            return View(new NatoBodyItemViewModel(unarchivedNatoBody));
        }

        /// <summary>
        /// Archives the supplied <see cref="NatoBody"/>.
        /// </summary>
        /// <param name="model">NATO body to delete.</param>
        /// <returns>Redirect to Index on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(NatoBodyItemViewModel model)
        {
            var unarchivedNatoBody = _natoBodyService.Get(model.Id);
            if (unarchivedNatoBody.CanArchive())
            {
                _natoBodyService.Archive(unarchivedNatoBody);
            }

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Gets a list of all archived <see cref="NatoBody"/> entities.
        /// </summary>
        /// <returns>View containing all of the archived <see cref="NatoBody"/> entities. </returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archived()
        {
            var archivedNatoBodies = _natoBodyService
                .GetArchivedEntities()
                .Select(natoBody => new NatoBodyItemViewModel(natoBody));

            return View(archivedNatoBodies);
        }

        /// <summary>
        /// Reinstate an existing <see cref="NatoBody"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="NatoBody"/> to reinstate. </param>
        /// <returns>Confirmation view to reinstate the Nato Body.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Reinstate(int id)
        {
            var archivedNatoBody = _natoBodyService.Get(id, true);
            return View(new NatoBodyItemViewModel(archivedNatoBody));
        }

        /// <summary>
        /// Processes a request to reinstate a <see cref="NatoBody"/>.
        /// </summary>
        /// <param name="model">Details of the <see cref="NatoBody"/> to reinstate. </param>
        /// <returns>Redirect to <see cref="Archived"/> on success. </returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(NatoBodyItemViewModel model)
        {
            var archivedNatoBody = _natoBodyService.Get(model.Id, true);
            _natoBodyService.Archive(archivedNatoBody, false);

            return RedirectToAction("Archived");
        }
    }
}
