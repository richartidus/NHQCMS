using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Base permission attribute.
    /// </summary>
    public abstract class BaseAuthorizeAttribute : AuthorizeAttribute
    {
        /// <summary>
        /// Gets a view informing the user that access is denied.
        /// </summary>
        /// <returns>Result containing error message that user does not have permission.</returns>
        public static ActionResult GetAccessDeniedResult()
        {
            var errorAlert = new ErrorAlertView
            {
                Title = "Access Denied",
                Message = "You do not have the required permission(s) to view this page."
            };

            return errorAlert.ErrorViewResult;
        }

        /// <summary>
        /// Gets a partial view informing the user that access is denied.
        /// </summary>
        /// <returns>Result containing error message that user does not have permission.</returns>
        public static PartialViewResult GetAccessDeniedPartialResult()
        {
            var errorAlert = new ErrorAlertView
            {
                Title = "Access Denied",
                Message = "You do not have the required permission(s) to view this page."
            };

            return errorAlert.ErrorPartialViewResult;
        }

        /// <summary>
        /// Gets the ID property value from the context..
        /// </summary>
        /// <param name="context">The context to get the ID property from.</param>
        /// <param name="idProperty">The name of the property which holds the ID to resolve.</param>
        /// <returns>The ID property value.</returns>
        protected int FetchIdValue(ControllerContext context, string idProperty)
        {
            var returnValue = default(int);

            if (string.IsNullOrWhiteSpace(idProperty) == false)
            {
                returnValue = Convert.ToInt32(context.Controller.ValueProvider.GetValue(idProperty).AttemptedValue);
            }

            return returnValue;
        }
    }
}
