using Nato.Cms.App.Web.Builders;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.Exceptions;
using Nato.Cms.Domain.Services.MilitaryServiceServices;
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
            var builder = new MilitaryServiceViewModelBuilder();
            foreach (var model in militaryServices)
            {
                var viewModel = builder.SetDomainModel(model)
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
            var militaryService = UnitOfWork.GetRepository<MilitaryService>()
                .Get(ms => (ms.Id == id))
                .FirstOrDefault();
            var builder = new MilitaryServiceViewModelBuilder();
            var viewModel = builder.SetDomainModel(militaryService)
                .Build();

            return View(viewModel);
        }

        /// <summary>
        /// The post-back action for updating a <see cref="MilitaryService"/> entity.
        /// </summary>
        /// <param name="viewModel">View model containing updating information.</param>
        /// <returns>Details page containing model errors, or the index page for a <see cref="MilitaryService"/> object.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Details(MilitaryServiceViewModel viewModel)
        {
            ActionResult returnResult = View(viewModel);
            if (ModelState.IsValid)
            {
                try
                {
                    _militaryService_Service.SaveMilitaryService(viewModel.ToDomainModel());
                    returnResult = RedirectToAction("Index");
                }
                catch (ModelInvalidException ex)
                {
                    ModelState.AddModelErrors(ex.ModelErrors);
                }
            }

            return returnResult;
        }

        /// <summary>
        /// Returns a view for creating a <see cref="MilitaryService"/>.
        /// </summary>
        /// <returns>A view for creating a new Military Service.</returns>
        [HttpGet]
        public ActionResult New()
        {
            return View(new MilitaryServiceViewModel());
        }

        /// <summary>
        /// Post back action for adding a new <see cref="MilitaryServiceViewModel"/>.
        /// </summary>
        /// <param name="viewModel">Data from the view.</param>
        /// <returns>Back to the Index page.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New(MilitaryServiceViewModel viewModel)
        {
            ActionResult returnResult = View(viewModel);
            if (ModelState.IsValid)
            {
                try
                {
                    _militaryService_Service.SaveMilitaryService(viewModel.ToDomainModel());
                    returnResult = RedirectToAction("Index");
                }
                catch (ModelInvalidException ex)
                {
                    ModelState.AddModelErrors(ex.ModelErrors);
                }
            }

            return returnResult;
        }

        /// <summary>
        /// Archive the <see cref="MilitaryService"/>.
        /// </summary>
        /// <param name="id">The Id of the <see cref="MilitaryService"/> to archive.</param>
        /// <returns>Back to the Index page.</returns>
        [HttpGet]
        public ActionResult Archive(int id)
        {
            var viewModelBuilder = new MilitaryServiceViewModelBuilder();
            var militaryService = UnitOfWork.GetRepository<MilitaryService>().Get(id);
            var viewModel = viewModelBuilder.SetDomainModel(militaryService).Build();

            return View(viewModel);
        }

        /// <summary>
        /// Post back action for archiving a <see cref="MilitaryService"/>.
        /// </summary>
        /// <param name="viewModel">View model containing information on the military service to archive.</param>
        /// <returns>Index page for viewing <see cref="MilitaryService"/> entities.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(MilitaryServiceViewModel viewModel)
        {
            var militaryService = UnitOfWork.GetRepository<MilitaryService>().Get(viewModel.Id);
            if (militaryService != null)
            {
                _militaryService_Service.Archive(militaryService);
            }

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Unarchive a <see cref="MilitaryService"/> entity.
        /// </summary>
        /// <param name="id">Id of the military service to unarchive.</param>
        /// <returns>Index page for view <see cref="MilitaryService"/> entities.</returns>
        [HttpGet]
        public ActionResult UnArchive(int id)
        {
            var militaryService = UnitOfWork.GetRepository<MilitaryService>().Get(id);
            if (militaryService != null)
            {
                _militaryService_Service.UnArchive(militaryService);
            }

            return RedirectToAction("Index");
        }
    }
}