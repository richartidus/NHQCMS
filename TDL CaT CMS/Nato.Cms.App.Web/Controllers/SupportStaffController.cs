using System.Data.Entity.Infrastructure;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.Exceptions;
using Nato.Cms.Domain.Services.SupportStaffServices;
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
        /// Service to work with <see cref="SupportStaff"/>.
        /// </summary>
        private readonly SupportStaffService _supportStaffService;

        /// <summary>
        /// Initializes a new instance of the <see cref="SupportStaffController"/> class.
        /// </summary>
        /// <param name="logger"><see cref="ILogger"/> to write log messages to.</param>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public SupportStaffController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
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
                    _supportStaffService.Save(viewModel.ToDomainModel());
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
                var viewModel = ConvertToViewModel(entity);
                result = View("Update", viewModel);
            }
            catch (EntityNotFoundException)
            {
                result = new HttpStatusCodeResult(HttpStatusCode.NotFound);
            }

            return result;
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

        /// <summary>
        /// Converts a support staff model to a view model.
        /// </summary>
        /// <param name="domainModel">The domain model to convert from.</param>
        /// <returns>View model representation of the passed domain model.</returns>
        private SupportStaffViewModel ConvertToViewModel(SupportStaff domainModel)
        {
            var viewModel = new SupportStaffViewModel
            {
                Id = domainModel.Id,
                Name = domainModel.Name,
                Abbreviation = domainModel.Abbreviation
            };

            return viewModel;
        }
    }
}
