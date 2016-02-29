using Microsoft.Ajax.Utilities;
using Nato.Cms.App.Web.Builders;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.MilitaryServices;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for CRUD operations for a <see cref="MilitaryService"/>.
    /// </summary>
    [RequireSuperUser]
    public class MilitaryServiceController : CmsController
    {
        /// <summary>
        /// Service for interaction with a <see cref="MilitaryService"/> entity.
        /// </summary>
        private readonly MilitaryServiceService _militaryService_Service;

        /// <summary>
        /// Initializes a new instance of the <see cref="MilitaryServiceController"/> class.
        /// </summary>
        /// <param name="logger">Service for adding log entries.</param>
        /// <param name="unitOfWork">Repositories to use for data access.</param>
        /// <param name="membershipService">Service to use when working with ASP.NET membership.</param>
        /// <param name="profileService">Service to use when accessing ASP.NET profile data.</param>
        public MilitaryServiceController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IMembershipService membershipService,
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
            _militaryService_Service = new MilitaryServiceService(unitOfWork);
        }

        /// <summary>
        /// A view for viewing all <see cref="MilitaryService"/> entities.
        /// </summary>
        /// <returns>Index page containing <see cref="MilitaryService"/> entities.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var militaryServiceViewModels = new List<MilitaryServiceViewModel>();
            var militaryServices = UnitOfWork.GetRepository<MilitaryService>().Get(true);
            foreach (var service in militaryServices)
            {
                var viewModel = MilitaryServiceViewModelBuilder
                    .NewBuilder()
                    .CreateViewModel(service)
                    .Build();
                militaryServiceViewModels.Add(viewModel);
            }

            return View(militaryServiceViewModels);
        }

        /// <summary>
        /// A view for viewing a single <see cref="MilitaryService"/> entity.
        /// </summary>
        /// <param name="id">Id of the entity to be viewed.</param>
        /// <returns>Details page containing requested <see cref="MilitaryService"/> entity.</returns>
        [HttpGet]
        public ActionResult Details(int id)
        {
            var militaryService = UnitOfWork.GetRepository<MilitaryService>().Get(id);
            var viewModel = MilitaryServiceViewModelBuilder
                .NewBuilder()
                .CreateViewModel(militaryService)
                .Build();
            return View(viewModel);
        }

        /// <summary>
        /// The post-back action for updating a <see cref="MilitaryService"/> entity.
        /// </summary>
        /// <param name="viewModel">View model containing updating information.</param>
        /// <returns>Details page containing model errors, or the index page for a <see cref="MilitaryService"/> object.</returns>
        [HttpPost]
        public ActionResult Details(MilitaryServiceViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            ValidateMilitaryServiceViewModel(viewModel);
            if (ModelState.IsValid)
            {
                _militaryService_Service.SaveMilitaryService(viewModel);
                returnResult = RedirectToAction("Index");
            }
            else
            {
                returnResult = View(viewModel);
            }

            return returnResult;
        }

        /// <summary>
        /// Validate that the military service view model does not contain values that already exist.
        /// If they do, add model errors to the model state.
        /// </summary>
        /// <param name="viewModel">View model to validate.</param>
        private void ValidateMilitaryServiceViewModel(MilitaryServiceViewModel viewModel)
        {
            if (_militaryService_Service.NameExists(viewModel))
            {
                ModelState.AddModelError(
                    nameof(viewModel.Name),
                    $"The Name {viewModel.Name} already exists.");
            }

            // If the Abbreviation already exists, add an error to the model state.
            if (_militaryService_Service.AbbreviationExists(viewModel))
            {
                ModelState.AddModelError(
                    nameof(viewModel.Abbreviation),
                    $"The Abbreviation {viewModel.Abbreviation} already exists.");
            }
        }
    }
}