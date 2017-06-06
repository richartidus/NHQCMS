using System.Web.Mvc;
using System.Web.Routing;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Global filter for logging the events an action raises.
    /// </summary>
    /// <remarks>
    /// Based on http://stackoverflow.com/questions/9383808/how-can-i-intercept-all-controller-calls-in-an-mvc-application.
    /// </remarks>
    public class GlobalActionLogFilterAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// Logger to log the events to.
        /// </summary>
        private ILogger m_logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="GlobalActionLogFilterAttribute"/> class.
        /// </summary>
        /// <param name="logger">Logger to log the events to.</param>
        public GlobalActionLogFilterAttribute(ILogger logger)
        {
            m_logger = logger;
        }

        /// <summary>
        /// Event called before an action is executed.
        /// </summary>
        /// <param name="filterContext">The context the action will be executed in.</param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            Log("OnActionExecuting", filterContext.RouteData);
        }

        /// <summary>
        /// Event called after an action has been executed.
        /// </summary>
        /// <param name="filterContext">The context the action ran in.</param>
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            Log("OnActionExecuted", filterContext.RouteData);
        }

        /// <summary>
        /// Event called before a result is generated.
        /// </summary>
        /// <param name="filterContext">The context the result will be created in.</param>
        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            Log("OnResultExecuting", filterContext.RouteData);
        }

        /// <summary>
        /// Event called after a result has been created.
        /// </summary>
        /// <param name="filterContext">The context the result was created in.</param>
        public override void OnResultExecuted(ResultExecutedContext filterContext)
        {
            Log("OnResultExecuted", filterContext.RouteData);
        }

        /// <summary>
        /// Records an event in the logger.
        /// </summary>
        /// <param name="eventName">The event the log entry is for.</param>
        /// <param name="routeData">The RouteData of the context the event is running in.</param>
        private void Log(string eventName, RouteData routeData)
        {
            var controllerName = routeData.Values["controller"];
            var actionName = routeData.Values["action"];
            var message = string.Format(
                "Controller: {0} | Action: {1} | Method: {2}",
                controllerName,
                actionName,
                eventName);
            m_logger.Trace(message);
        }
    }
}
