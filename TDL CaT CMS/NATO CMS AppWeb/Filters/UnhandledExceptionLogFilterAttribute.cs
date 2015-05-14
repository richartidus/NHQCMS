using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Common.Logging;
using System;
using System.Net;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Filter that logs unhandled exceptions.
    /// </summary>
    public class UnhandledExceptionLogFilterAttribute : HandleErrorAttribute
    {
        /// <summary>
        /// Logger to log to.
        /// </summary>
        private readonly ILogger m_logger;

        /// <summary>
        /// Creates a new unhandled exception filter.
        /// </summary>
        /// <param name="logger">The logger to log the exceptions to.</param>
        public UnhandledExceptionLogFilterAttribute(ILogger logger)
        {
            m_logger = logger;
        }

        /// <summary>
        /// Event that is raised when an unhandled exception is thrown. Writes the exception to the logger.
        /// </summary>
        /// <param name="filterContext">The context the exception was in.</param>
        public override void OnException(ExceptionContext filterContext)
        {
            var logMessage = String.Format("Uncaught exception | {0}\n{1}",
                filterContext.Exception.Message, filterContext.Exception.StackTrace ?? "Null stack trace");
            var errorId = Guid.NewGuid().ToString();
            m_logger.Log(logMessage, LogEntry.LogType.Fatal, errorId);

            var errorAlert = new ErrorAlertView
            {
                Title = "System Error",
                Message = "An unknown error has occurred within the system.",
                Description = "Error Reference: " + errorId
            };

            if (filterContext.RequestContext.HttpContext.Request.ContentType.StartsWith("application/json",
                StringComparison.OrdinalIgnoreCase))
            {
                filterContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                filterContext.Result = errorAlert.ErrorJsonResult;
            }
            else if (filterContext.RequestContext.HttpContext.Request.IsAjaxRequest())
            {
                filterContext.Result = errorAlert.ErrorPartialViewResult;
            }
            else
            {
                filterContext.Result = errorAlert.ErrorViewResult;
            }

            filterContext.ExceptionHandled = true;
            base.OnException(filterContext);
        }
    }
}