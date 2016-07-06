using System.Web.Helpers;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Authorize attribute to require <see cref="AntiForgery"/> token checks for Ajax requests.
    /// </summary>
    public class ValidateAjaxAntiForgeryTokenAttribute : BaseAuthorizeAttribute
    {
        /// <summary>
        /// Adds <see cref="AntiForgery"/> token check to the standard MVC authorization method.
        /// </summary>
        /// <param name="filterContext">The context the authorization is running in.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var antiForgeryHelper = new AntiForgeryHelper(filterContext.HttpContext.Request);
            antiForgeryHelper.ValidateAntiForgeryToken();

            base.OnAuthorization(filterContext);
        }
    }
}
