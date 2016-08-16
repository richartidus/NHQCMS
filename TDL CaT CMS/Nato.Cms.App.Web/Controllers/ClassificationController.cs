using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Classification actions.
    /// </summary>
    [RequireSuperUser]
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
        public ActionResult Index()
        {
            var classifications = GetRepository<Classification>().Get()
                .Select(
                    classification => new ClassificationViewModel(classification))
                .OrderBy(classification => classification.Name);

            return View("Index", classifications);
        }

        // <summary>
        // Creates a view with a blank form to create a new Classification.
        // </summary>
        // <returns>View with a blank new form.</returns>
        public ActionResult New()
        {
            return View("New", new ClassificationViewModel());
        }

        /// <summary>
        /// Returns all archived <see cref="Classification"/> entities within a view.
        /// </summary>
        /// <returns>All archived <see cref="Classification"/> entities within a view.</returns>
        [HttpGet]
        public ActionResult Archived()
        {
            var archivedClassifications = _classificationService
                .GetArchivedEntities()
                .Select(archivedClassification => new ClassificationViewModel(archivedClassification));

            return View(archivedClassifications);
        }
    }
}
