using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.MilitaryServices;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for CRUD operations for a <see cref="MilitaryService"/>.
    /// </summary>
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
        public MilitaryServiceController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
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
            var militaryServices = _militaryService_Service.GetAll()
                .ToList()
                .Select(militaryService => new MilitaryServiceItemViewModel(militaryService));
            var viewModel = new MilitaryServiceViewModel(militaryServices)
            {
                IsSuperUser = GetCurrentUser().SuperUser
            };

            return View(viewModel);
        }

        /// <summary>
        /// A view for viewing a single <see cref="MilitaryService"/> entity.
        /// </summary>
        /// <param name="id">Id of the entity to be viewed.</param>
        /// <returns>Details page containing requested <see cref="MilitaryService"/> entity.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Update(int id)
        {
            var militaryService = _militaryService_Service.Get(id);
            var viewModel = new MilitaryServiceItemViewModel(militaryService);

            return View(viewModel);
        }

        /// <summary>
        /// The post-back action for updating a <see cref="MilitaryService"/> entity.
        /// </summary>
        /// <param name="viewModel">View model containing updating information.</param>
        /// <returns>Details page containing model errors, or the index page for a <see cref="MilitaryService"/> object.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Update(MilitaryServiceItemViewModel viewModel)
        {
            ActionResult returnResult = View(viewModel);
            if (ModelState.IsValid)
            {
                try
                {
                    _militaryService_Service.Save(viewModel.ToDomainModel());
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
        [RequireSuperUser]
        public ActionResult New()
        {
            return View(new MilitaryServiceItemViewModel());
        }

        /// <summary>
        /// Post back action for adding a new <see cref="MilitaryServiceItemViewModel"/>.
        /// </summary>
        /// <param name="viewModel">Data from the view.</param>
        /// <returns>Back to the Index page.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult New(MilitaryServiceItemViewModel viewModel)
        {
            ActionResult returnResult = View(viewModel);
            if (ModelState.IsValid)
            {
                try
                {
                    _militaryService_Service.Save(viewModel.ToDomainModel());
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
        [RequireSuperUser]
        public ActionResult Archive(int id)
        {
            var militaryService = _militaryService_Service.Get(id, true);
            var viewModel = new MilitaryServiceItemViewModel(militaryService);

            return View(viewModel);
        }

        /// <summary>
        /// Post back action for archiving a <see cref="MilitaryService"/>.
        /// </summary>
        /// <param name="viewModel">View model containing information on the military service to archive.</param>
        /// <returns>Index page for viewing <see cref="MilitaryService"/> entities.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(MilitaryServiceItemViewModel viewModel)
        {
            var militaryService = _militaryService_Service.Get(viewModel.Id, true);
            _militaryService_Service.Archive(militaryService);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Return the confirmation view for reinstating a <see cref="MilitaryService"/>.
        /// </summary>
        /// <param name="id">Id of the military service to reinstate.</param>
        /// <returns>Confirmation view for reinstating a <see cref="MilitaryService"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Reinstate(int id)
        {
            var archivedMilitaryService = _militaryService_Service.Get(id, true);

            return View(new MilitaryServiceItemViewModel(archivedMilitaryService));
        }

        /// <summary>
        /// Process the request to reinstate a <see cref="MilitaryService"/>.
        /// </summary>
        /// <param name="viewModel">View model containing details to reinstate a <see cref="MilitaryService"/> with.</param>
        /// <returns>Redirection to Archived on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        public ActionResult Reinstate(MilitaryServiceItemViewModel viewModel)
        {
            var militaryService = _militaryService_Service.Get(viewModel.Id, true);
            _militaryService_Service.Archive(militaryService, false);

            return RedirectToAction("Archived");
        }

        /// <summary>
        /// Returns the view for all archived <see cref="MilitaryService"/> entities.
        /// </summary>
        /// <returns>View for all archived <see cref="MilitaryService"/> entities.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archived()
        {
            var militaryServices = _militaryService_Service
                .GetAllArchived()
                .Select(militaryService => new MilitaryServiceItemViewModel(militaryService));

            return View(militaryServices);
        }
    }
}