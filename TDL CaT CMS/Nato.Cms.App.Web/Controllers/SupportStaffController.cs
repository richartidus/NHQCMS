using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.SupportStaffs;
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
    /// Controller for managing Support Staff.
    /// </summary>
    public class SupportStaffController : CmsController
    {
        /// <summary>
        /// Service to work with <see cref="SupportStaff"/>.
        /// </summary>
        private readonly SupportStaffService _supportStaffService;

        /// <summary>
        /// Initializes a new instance of the <see cref="SupportStaffController"/> class.
        /// </summary>
        /// <param name="logger"><see cref="ILogger"/> to write log messages to.</param>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        /// <param name="sharePointWebService">Service for working with SharePoint <see cref="Web"/>s.</param>
        /// <param name="permissionChecker">Permission Checker.</param>
        public SupportStaffController(
            ILogger logger,
            UnitOfWork unitOfWork,
            ISharePointWebService sharePointWebService,
            PermissionChecker permissionChecker)
            : base(logger, unitOfWork)
        {
            _supportStaffService = new SupportStaffService(unitOfWork, sharePointWebService, permissionChecker);
        }

        /// <summary>
        /// Gets a list of Support Staff within the system.
        /// </summary>
        /// <returns>View containing a table of support staff.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var supportStaffs = _supportStaffService.GetAll()
                .ToList()
                .Select(supportStaff => new SupportStaffItemViewModel(supportStaff));

            var viewModel = new SupportStaffViewModel(supportStaffs)
            {
                IsSuperUser = GetCurrentUser().SuperUser
            };

            return View("Index", viewModel);
        }

        /// <summary>
        /// Gets the new view to create a new Support Staff group.
        /// </summary>
        /// <returns>View containing the form to create a new Support Staff group.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult New()
        {
            return View(new SupportStaffItemViewModel());
        }

        /// <summary>
        /// Processes data from the new view form.
        /// </summary>
        /// <param name="viewModel">Form data from the view.</param>
        /// <returns>View containing the saving result.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")] SupportStaffItemViewModel viewModel)
        {
            ActionResult result = View("New", viewModel);

            if (ModelState.IsValid)
            {
                try
                {
                    _supportStaffService.Create(viewModel.ToDomainModel());
                    result = RedirectToAction("Index");
                }
                catch (ModelInvalidException modelInvalidException)
                {
                    ModelState.AddModelErrors(modelInvalidException.ModelErrors);
                }
            }

            return result;
        }

        /// <summary>
        /// Gets a list of all archived <see cref="SupportStaff"/> entities.
        /// </summary>
        /// <returns>View containing table of results.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archived()
        {
            var archivedSupportStaff = _supportStaffService
                .GetAllArchived()
                .Select(supportStaff => new SupportStaffItemViewModel(supportStaff));

            return View(archivedSupportStaff);
        }

        /// <summary>
        /// Retrieve a <see cref="SupportStaff"/> for archiving.
        /// </summary>
        /// <param name="id">Id of the <see cref="SupportStaff"/> to retrieve for archiving.</param>
        /// <returns>Confirmation view to archive a <see cref="SupportStaff"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archive(int id)
        {
            var unarchivedSupportStaff = _supportStaffService.Get(id);
            return View(new SupportStaffItemViewModel(unarchivedSupportStaff));
        }

        /// <summary>
        /// Processes a request to archive a <see cref="SupportStaff"/>.
        /// </summary>
        /// <param name="model">Details of the Support Staff to archive.</param>
        /// <returns>Redirect to Index on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(SupportStaffItemViewModel model)
        {
            var supportStaff = _supportStaffService.Get(model.Id);
            _supportStaffService.Archive(supportStaff);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Gets a form to update the requested Support Staff.
        /// </summary>
        /// <param name="id">The ID of the Support Staff to update.</param>
        /// <returns>View containing form to update Support Staff.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Update(int id)
        {
            var supportStaff = _supportStaffService.Get(id);
            return View(new SupportStaffItemViewModel(supportStaff));
        }

        /// <summary>
        /// Processes an update to a SupportStaff entity.
        /// </summary>
        /// <param name="viewModel">The form data to use for the update.</param>
        /// <returns>Redirect to index on success, update form with error otherwise.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Update(SupportStaffItemViewModel viewModel)
        {
            ActionResult result = View(viewModel);

            if (ModelState.IsValid)
            {
                try
                {
                    var supportStaffToUpdate = _supportStaffService.Get(viewModel.Id);
                    var currentName = supportStaffToUpdate.Name;

                    var updatedSupportStaff = viewModel.ToUpdatedDomainModel(supportStaffToUpdate);

                    _supportStaffService.Update(updatedSupportStaff, currentName);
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
        /// Returns the confirmation view for reinstating a <see cref="SupportStaff"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="SupportStaff"/> to reinstate.</param>
        /// <returns>Confirmation view for reinstating a <see cref="SupportStaff"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Reinstate(int id)
        {
            var archivedSupportStaff = _supportStaffService.Get(id, true);
            return View(new SupportStaffItemViewModel(archivedSupportStaff));
        }

        /// <summary>
        /// Processes a request to reinstate a <see cref="SupportStaff"/>.
        /// </summary>
        /// <param name="model">Details of teh <see cref="SupportStaff"/> to reinstate.</param>
        /// <returns>Redirect to <see cref="Archived"/> on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        public ActionResult Reinstate(SupportStaffItemViewModel model)
        {
            var archivedSupportStaff = _supportStaffService.Get(model.Id, true);
            _supportStaffService.Archive(archivedSupportStaff, false);

            return RedirectToAction("Archived");
        }
    }
}
