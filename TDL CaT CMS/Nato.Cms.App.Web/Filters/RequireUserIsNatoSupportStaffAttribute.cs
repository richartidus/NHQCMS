using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Ninject;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Attribute for verifying that the current user is a Support Staff user.
    /// </summary>
    public class RequireUserIsNatoSupportStaffAttribute : AuthorizeAttribute
    {
        /// <summary>
        /// Ensures that the user must be a Support Staff user.
        /// </summary>
        /// <param name="filterContext">The current context that the authorization is currently running in.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();
            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(filterContext.HttpContext.User.Identity.Name);

            if (currentUser == null || !currentUser.IsNatoHqStaff())
            {
                var errorAlert = new ErrorAlertView
                {
                    Title = "Access Denied",
                    Message = "You do not have the correct permissions to access this page or perform this operation."
                };

                filterContext.Result = errorAlert.ErrorViewResult;
            }
        }
    }
}