using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Builders.BuilderQueries;
using Nato.Cms.App.Web.Builders.Exceptions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Logs;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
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
        public LogsController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _logService = new LogService(unitOfWork);
        }

        /// <summary>
        /// View for viewing logs.
        /// </summary>
        /// <returns>Index page.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var filterViewModel = new LogsFilterViewModel(new LogEntryQuery(), LogService.GetLogViewingLimit());
            return View(filterViewModel);
        }

        /// <summary>
        /// Return <see cref="LogEntry"/> entities, using an error reference.
        /// </summary>
        /// <param name="errorReference">Error reference to retrieve logs with.</param>
        /// <returns><see cref="LogEntry"/> entities, using an error reference.</returns>
        [HttpPost]
        public JsonResult LogsByReference(string errorReference)
        {
            var jsonContainer = new JsonContainer();
            try
            {
                var logs = _logService.GetLogsByErrorReference(errorReference);
                jsonContainer.Success = true;
                jsonContainer.Values = logs;
            }
            catch (Exception exception)
            {
                var reference = Logger.LogUnhandledException(exception);
                jsonContainer.ErrorMessage =
                    $"An error occurred executing the query. Please contact your system administrator. <br/> Error Reference: {reference}";
            }

            return Json(jsonContainer, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Return <see cref="LogEntry"/> entities, using default query values.
        /// </summary>
        /// <returns><see cref="LogEntry"/> entities, using default query values.</returns>
        /// <param name="viewModel">View model containing filter information.</param>
        [HttpPost]
        public JsonResult LogsByQuery(LogsFilterViewModel viewModel)
        {
            var result = default(JsonResult);
            var jsonContainer = new JsonContainer();
            try
            {
                var query = viewModel.ToQuery();
                var logs = _logService.GetLogsByQuery(query);
                jsonContainer.Success = true;
                jsonContainer.Values = logs;
                result = Json(jsonContainer, JsonRequestBehavior.AllowGet);
            }
            catch (TimeComparisonException exception)
            {
                Logger.Error(exception.Message);
                jsonContainer.ErrorMessage = "To Date must be greater than From Date.";
            }
            catch (Exception exception)
            {
                var reference = Logger.LogUnhandledException(exception);
                jsonContainer.ErrorMessage =
                    $"An error occurred executing the query. Please contact your system administrator. <br/> Error Reference: {reference}";
            }

            return result;
        }
    }
}