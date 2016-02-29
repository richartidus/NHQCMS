using Microsoft.Ajax.Utilities;
using Nato.Cms.App.Web.Builders;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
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

        [HttpPost]
        public ActionResult Details(MilitaryServiceViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                // Check if the Name already exists in the database.
                var nameAlreadyExists = UnitOfWork.GetRepository<MilitaryService>()
                    .Get(militaryService => militaryService.Name.ToLower() == viewModel.Name.ToLower()
                    && militaryService.Id != viewModel.Id)
                    .Any();

                // Check that the Abbreviation already exists in the database.
                var abbreviationAlreadyExists = UnitOfWork.GetRepository<MilitaryService>()
                    .Get(militaryService => militaryService.Abbreviation.ToLower() == viewModel.Abbreviation.ToLower()
                    && militaryService.Id != viewModel.Id)
                    .Any();

                // If the Name exists, add an error to the model state.
                if (nameAlreadyExists)
                {
                    ModelState.AddModelError(
                        nameof(viewModel.Name),
                        $"The Name {viewModel.Name} already exists.");
                }

                // If the Abbreviation already exists, add an error to the model state.
                if (abbreviationAlreadyExists)
                {
                    ModelState.AddModelError(
                        nameof(viewModel.Abbreviation),
                        $"The Abbreviation {viewModel.Abbreviation} already exists.");
                }

                if (!nameAlreadyExists && !abbreviationAlreadyExists)
                {

                    var itemToUpdate = UnitOfWork
                        .GetRepository<MilitaryService>()
                        .Get(viewModel.Id);
                    itemToUpdate.Name = viewModel.Name;
                    itemToUpdate.Abbreviation = viewModel.Abbreviation;

                    UnitOfWork.GetRepository<MilitaryService>().Save(itemToUpdate);
                }
            }

            return View(viewModel);
        }
    }
}