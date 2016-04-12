using System.Web.Mvc;
using Nato.Cms.App.Web.Builders.BuilderQueries;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models.Logs;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.LogServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Responsible for viewing Logs.
    /// </summary>
    [RequireSuperUser]
    public class LogsController : CmsController
    {
        /// <summary>
        /// Service for interacting with <see cref="LogEntry"/> entities.
        /// </summary>
        private readonly LogService _logService;

        /// <summary>
        /// Initializes a new instance of the <see cref="LogsController"/> class.
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Unit of Work for interaction with the database.</param>
        /// <param name="notificationService">Service to use for creating notifications.</param>
        public LogsController(
            ILogger logger,
            UnitOfWork unitOfWork,
            INotificationService notificationService)
            : base(logger, unitOfWork)
        {
            _logService = new LogService(unitOfWork);
        }

        /// <summary>
        /// View for viewing logs.
        /// </summary>
        /// <returns>Index page.</returns>
        public ActionResult Index()
        {
            var filterViewModel = new LogsFilterViewModel(new LogEntryQuery());
            return View(filterViewModel);
        }

        /// <summary>
        /// Return <see cref="LogEntry"/> entities, using default query values.
        /// </summary>
        /// <returns><see cref="LogEntry"/> entities, using default query values.</returns>
        [HttpGet]
        public JsonResult Logs()
        {
            var query = new LogEntryQuery();
            var logs = _logService.GetLogsByQuery(query);
            return Json(logs, JsonRequestBehavior.AllowGet);
        }
    }
}