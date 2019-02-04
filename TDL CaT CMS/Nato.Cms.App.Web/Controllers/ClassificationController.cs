using System.Linq;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.Classifications;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Classification actions.
    /// </summary>
    public class ClassificationController : CmsController
    {
        /// <summary>
        /// Service for interacting with <see cref="Classification"/> entities.
        /// </summary>
        private readonly ClassificationService _classificationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ClassificationController"/> class.
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        public ClassificationController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _classificationService = new ClassificationService(unitOfWork);
        }

        /// <summary>
        /// Loads the Index view containing a list of Classifications.
        /// </summary>
        /// <returns>View containing Index page.</returns>
        [RequireSuperUserOrIsNatoSupportStaff]
        public ActionResult Index()
        {
            var classifications = _classificationService.GetAll()
                .OrderBy(classification => classification.Position)
                .ToList()
                .Select(classification => new ClassificationItemViewModel(classification));

            var viewModel = new ClassificationViewModel(classifications)
            {
                IsSuperUser = GetCurrentUser().SuperUser
            };

            return View("Index", viewModel);
        }

        /// <summary>
        /// Swaps the positions of two <see cref="Classification"/> entities.
        /// </summary>
        /// <param name="classificationAId">Id of the first <see cref="Classification"/> to swap.</param>
        /// <param name="classificationBId">Id of the second <see cref="Classification"/> to swap.</param>
        /// <returns>OK result.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAjaxAntiForgeryToken]
        public HttpStatusCodeResult SwapPositions(int classificationAId, int classificationBId)
        {
            var classificationA = _classificationService.Get(classificationAId);
            var classificationB = _classificationService.Get(classificationBId);

            _classificationService.SwapPositions(classificationA, classificationB);

            return new HttpStatusCodeResult(HttpStatusCode.OK);
        }

        /// <summary>
        /// Creates a view with a blank form to create a new Classification.
        /// </summary>
        /// <returns>View with a blank new form.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult New()
        {
            return View("New", new NewClassificationViewModel());
        }

        /// <summary>
        /// Processes a request to create a new <see cref="Classification"/>.
        /// </summary>
        /// <param name="viewModel">View model containing details to create the new <see cref="Classification"/> from.</param>
        /// <returns>Redirect to index on success, view with errors on failure.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult New(NewClassificationViewModel viewModel)
        {
            ActionResult result = View(viewModel);
            if (ModelState.IsValid)
            {
                try
                {
                    var domainModel = new NewClassificationDomainModelBuilder(_classificationService)
                        .SetViewModel(viewModel)
                        .Build();

                    _classificationService.Save(domainModel);
                    result = RedirectToAction("Index");
                }
                catch (ModelInvalidException ex)
                {
                    ModelState.AddModelErrors(ex.ModelErrors);
                }
            }

            return result;
        }

        /// <summary>
        /// Returns all archived <see cref="Classification"/> entities within a view.
        /// </summary>
        /// <returns>All archived <see cref="Classification"/> entities within a view.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archived()
        {
            var archivedClassifications = _classificationService
                .GetAllArchived()
                .Select(archivedClassification => new ClassificationItemViewModel(archivedClassification));

            return View(archivedClassifications);
        }

        /// <summary>
        /// Archives an existing <see cref="Classification"/>.
        /// </summary>
        /// <param name="id"><see cref="DataStoreEntityBase.Id"/> of the  <see cref="Classification"/> to archive.</param>
        /// <returns>Confirmation view to archive the <see cref="Classification"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archive(int id)
        {
            var unarchivedClassification = _classificationService.Get(id);

            return View(new ClassificationItemViewModel(unarchivedClassification));
        }

        /// <summary>
        /// Processes a request to archive a <see cref="Classification"/>.
        /// </summary>
        /// <param name="viewModel">Details of the <see cref="Classification"/> to archive.</param>
        /// <returns>Redirect to Index on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(ClassificationItemViewModel viewModel)
        {
            var returnResult = Archive(viewModel.Id);
            try
            {
                var classification = _classificationService.Get(viewModel.Id);
                _classificationService.Archive(classification);
                returnResult = RedirectToAction("Index");
            }
            catch (ModelInvalidException ex)
            {
                ModelState.AddModelErrors(ex.ModelErrors);
                Response.StatusCode = 400;
            }

            return returnResult;
        }

        /// <summary>
        /// Reinstate an existing <see cref="Classification"/>.
        /// </summary>
        /// <param name="id">The Id of the <see cref="Classification"/> to reinstate.</param>
        /// <returns>Confirmation view to reinstate symbol.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Reinstate(int id)
        {
            var archivedClassification = _classificationService.Get(id, true);

            return View(new ClassificationItemViewModel(archivedClassification));
        }

        /// <summary>
        /// Processes a request to reinstate a <see cref="Classification"/>.
        /// </summary>
        /// <param name="viewModel">Details of the <see cref="Classification"/> to reinstate.</param>
        /// <returns>Redirect to Archived view on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(ClassificationItemViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            try
            {
                var classification = _classificationService.Get(viewModel.Id, true);
                _classificationService.Archive(classification, false);
                returnResult = RedirectToAction("Index");
            }
            catch (ModelInvalidException ex)
            {
                ModelState.AddModelErrors(ex.ModelErrors);
                Response.StatusCode = 400;
            }

            return returnResult;
        }

        /// <summary>
        /// Gets the view to update an <see cref="Classification"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="Classification"/> to update.</param>
        /// <returns>Form to update the requested <see cref="Classification"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Update(int id)
        {
            var classification = _classificationService.Get(id);

            return View(new UpdateClassificationViewModel(classification));
        }

        /// <summary>
        /// Processes a request to update a <see cref="Classification"/>.
        /// </summary>
        /// <param name="viewModel">Details to update the requested <see cref="Classification"/> with.</param>
        /// <returns>Redirect to index on success, view with errors on failure.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Update(UpdateClassificationViewModel viewModel)
        {
            var result = View(viewModel) as ActionResult;

            if (ModelState.IsValid)
            {
                try
                {
                    var updatedModel = new UpdateClassificationDomainModelBuilder(_classificationService)
                        .SetViewModel(viewModel)
                        .Build();
                    _classificationService.Save(updatedModel);

                    result = RedirectToAction("Index");
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                    Response.StatusCode = 400;
                }
            }

            return result;
        }
    }
}
