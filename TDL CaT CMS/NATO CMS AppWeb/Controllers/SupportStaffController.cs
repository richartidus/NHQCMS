using System.Data.Entity.Infrastructure;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for managing Support Staff.
    /// </summary>
    [RequireSuperUser]
    public class SupportStaffController : CmsController
    {
        public SupportStaffController(
            ILogger logger, 
            UnitOfWork unitOfWork, 
            IMembershipService membershipService, 
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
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
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var domainModel = ConvertToDomainModel(viewModel);
                    GetRepository<SupportStaff>().Save(domainModel);

                    result = RedirectToAction("Index");
                }
                catch (DbUpdateException ex)
                {
                    if (SqlErrorHandler.CheckForUniqueError(ex))
                    {
                        ModelState.AddModelError(
                            string.Empty, 
                            "One or more fields contain a value that is already used within the system.");
                        result = View("New", viewModel);
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            else
            {
                result = View("New", viewModel);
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
                    var entity = ConvertToDomainModel(viewModel);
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
        /// Converts a support staff view model to a domain model.
        /// </summary>
        /// <param name="viewModel">The view model to convert from.</param>
        /// <returns>Domain model for the passed view model.</returns>
        private SupportStaff ConvertToDomainModel(SupportStaffViewModel viewModel)
        {
            var domainModel = new SupportStaff(viewModel.Name, viewModel.Id)
            {
                Abbreviation = viewModel.Abbreviation
            };

            return domainModel;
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
