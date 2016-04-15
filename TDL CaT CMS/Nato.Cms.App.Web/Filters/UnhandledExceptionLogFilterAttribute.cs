using System;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Logging;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Repositories;
using Ninject;
using Nato.Cms.Models.Domain;
using Nato.Cms.Domain.Repositories.Extensions;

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
        /// Initializes a new instance of the <see cref="UnhandledExceptionLogFilterAttribute"/> class.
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
            var assignedErrorId = m_logger.LogUnhandledException(filterContext.Exception);

            var errorAlert = default(ErrorAlertView);
            if (filterContext.Exception is BasePermissionException)
            {
                errorAlert = new ErrorAlertView
                {
                    Title = "Permission Denied",
                    Message = "You do not have the correct permission(s) to perform this action.",
                    Description =
                        "If you believe this to be an error contact system support with the following: " +
                        assignedErrorId,
                    ErrorReference = assignedErrorId,
                    IsSuperUser = UserIsSuperUser(filterContext)
                };
            }
            else
            {
                errorAlert = new ErrorAlertView
                {
                    Title = "System Error",
                    Message = "An unknown error has occurred within the system.",
                    ErrorReference = assignedErrorId,
                    IsSuperUser = UserIsSuperUser(filterContext)
                };
            }

            if (filterContext.RequestContext.HttpContext.Request.ContentType.StartsWith(
                "application/json",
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

        /// <summary>
        /// Indicates whether the user stored within the context is a super user, and is a member
        /// of the system.
        /// </summary>
        /// <param name="filterContext">Filter context to determine user information from.</param>
        /// <returns>
        /// Boolean value indicating whether the user stored within the context is a super user, and
        /// is a member of the system.
        /// </returns>
        private bool UserIsSuperUser(ExceptionContext filterContext)
        {
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();

            var userName = filterContext.HttpContext.User.Identity.Name;
            var user = unitOfWork.GetRepository<User>().GetByUsername(userName);

            return user != null && user.SuperUser;
        }
    }
}
