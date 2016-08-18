using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Builders;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.Exceptions;
using Nato.Cms.Logging;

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
            var militaryServices = GetRepository<MilitaryService>().Get()
                .Select(militaryService => new MilitaryServiceViewModel(militaryService));

            return View(militaryServices);
        }

        /// <summary>
        /// A view for viewing a single <see cref="MilitaryService"/> entity.
        /// </summary>
        /// <param name="id">Id of the entity to be viewed.</param>
        /// <returns>Details page containing requested <see cref="MilitaryService"/> entity.</returns>
        [HttpGet]
        public ActionResult Update(int id)
        {
            var militaryService = _militaryService_Service.Get(id);
            var viewModel = new MilitaryServiceViewModel(militaryService);

            return View(viewModel);
        }

        /// <summary>
        /// The post-back action for updating a <see cref="MilitaryService"/> entity.
        /// </summary>
        /// <param name="viewModel">View model containing updating information.</param>
        /// <returns>Details page containing model errors, or the index page for a <see cref="MilitaryService"/> object.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(MilitaryServiceViewModel viewModel)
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
        public ActionResult Archive(int id)
        {
            var militaryService = _militaryService_Service.Get(id, true);
            var viewModel = new MilitaryServiceViewModel(militaryService);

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
        public ActionResult Reinstate(int id)
        {
            var archivedMilitaryService = _militaryService_Service.Get(id, true);

            return View(new MilitaryServiceViewModel(archivedMilitaryService));
        }

        /// <summary>
        /// Process the request to reinstate a <see cref="MilitaryService"/>.
        /// </summary>
        /// <param name="viewModel">View model containing details to reinstate a <see cref="MilitaryService"/> with.</param>
        /// <returns>Redirection to Archived on success.</returns>
        [HttpPost]
        public ActionResult Reinstate(MilitaryServiceViewModel viewModel)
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
        public ActionResult Archived()
        {
            var militaryServices = _militaryService_Service
                .GetArchivedEntities()
                .Select(militaryService => new MilitaryServiceViewModel(militaryService));

            return View(militaryServices);
        }
    }
}