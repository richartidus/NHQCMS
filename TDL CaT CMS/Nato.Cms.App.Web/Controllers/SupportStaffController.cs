using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for managing Support Staff.
    /// </summary>
    [RequireSuperUser]
    public class SupportStaffController : CmsController
    {
        /// <summary>
        /// Service for working with SharePoint <see cref="Web"/>s.
        /// </summary>
        private readonly ISharePointWebService _sharePointWebService;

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
        public SupportStaffController(
            ILogger logger,
            UnitOfWork unitOfWork,
            ISharePointWebService sharePointWebService)
            : base(logger, unitOfWork)
        {
            _sharePointWebService = sharePointWebService;
            _supportStaffService = new SupportStaffService(unitOfWork);
        }

        /// <summary>
        /// Gets a list of Support Staff within the system.
        /// </summary>
        /// <returns>View containing a table of support staff.</returns>
        public ActionResult Index()
        {
            var supportStaffs = GetRepository<SupportStaff>().Get();
            return View("Index", supportStaffs);
        }

        /// <summary>
        /// Gets the new view to create a new Support Staff group.
        /// </summary>
        /// <returns>View containing the form to create a new Support Staff group.</returns>
        [HttpGet]
        public ActionResult New()
        {
            return View("New");
        }

        /// <summary>
        /// Processes data from the new view form.
        /// </summary>
        /// <param name="viewModel">Form data from the view.</param>
        /// <returns>View containing the saving result.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")] SupportStaffViewModel viewModel)
        {
            ActionResult result = View("New", viewModel);

            if (ModelState.IsValid)
            {
                try
                {
                    _supportStaffService.Save(viewModel.ToDomainModel(), _sharePointWebService);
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
        /// Gets a form to update the requested Support Staff.
        /// </summary>
        /// <param name="id">The ID of the Support Staff to update.</param>
        /// <returns>View containing form to update Support Staff.</returns>
        [HttpGet]
        public ActionResult Update(int id)
        {
            var result = default(ActionResult);

            try
            {
                var entity = GetRepository<SupportStaff>().Get(id);
                result = View("Update", new SupportStaffViewModel(entity));
            }
            catch (EntityNotFoundException)
            {
                result = new HttpStatusCodeResult(HttpStatusCode.NotFound);
            }

            return result;
        }

        /// <summary>
        /// Gets a list of all archived <see cref="SupportStaff"/> entities.
        /// </summary>
        /// <returns>View containing table of results.</returns>
        [HttpGet]
        public ActionResult Archived()
        {
            var archivedSupportStaff = _supportStaffService
                .GetArchivedEntities()
                .Select(supportStaff => new SupportStaffViewModel(supportStaff));

            return View(archivedSupportStaff);
        }

        /// <summary>
        /// Retrieve a <see cref="SupportStaff"/> for archiving.
        /// </summary>
        /// <param name="id">Id of the <see cref="SupportStaff"/> to retrieve for archiving.</param>
        /// <returns>Confirmation view to archive a <see cref="SupportStaff"/>.</returns>
        [HttpGet]
        public ActionResult Archive(int id)
        {
            var unarchivedSupportStaff = _supportStaffService.Get(id);
            return View(new SupportStaffViewModel(unarchivedSupportStaff));
        }

        /// <summary>
        /// Processes a request to archive a <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <param name="model">Details of the symbol to archive.</param>
        /// <returns>Redirect to Index on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(SupportStaffViewModel model)
        {
            var supportStaff = _supportStaffService.Get(model.Id);
            _supportStaffService.Archive(supportStaff);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Processes an update to a SupportStaff entity.
        /// </summary>
        /// <param name="viewModel">The form data to use for the update.</param>
        /// <returns>Redirect to index on success, update form with error otherwise.</returns>
        [HttpPost]
        public ActionResult Update(SupportStaffViewModel viewModel)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var entity = viewModel.ToDomainModel();
                    GetRepository<SupportStaff>().Save(entity);
                    result = RedirectToAction("Index");
                }
                catch (DbUpdateException ex)
                {
                    if (SqlErrorHandler.CheckForUniqueError(ex))
                    {
                        ModelState.AddModelError(
                            string.Empty,
                            "One or more fields contain a value that is already in use by another Support Staff group.");
                        result = View("Update", viewModel);
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            else
            {
                result = View("Update", viewModel);
            }

            return result;
        }
    }
}
