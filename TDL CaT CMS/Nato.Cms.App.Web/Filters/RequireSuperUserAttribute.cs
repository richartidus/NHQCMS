using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Ninject;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Authorize attribute to require the current user to have Super User permission.
    /// </summary>
    public class RequireSuperUserAttribute : AuthorizeAttribute
    {
        /// <summary>
        /// Adds the Super User check to the standard MVC authorization method.
        /// </summary>
        /// <param name="filterContext">The context the authorization is running in.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();
            var currentUser = unitOfWork.GetRepository<User>()
                .Get(user => string.Equals(user.Email, filterContext.RequestContext.HttpContext.User.Identity.Name, System.StringComparison.InvariantCultureIgnoreCase))
                .FirstOrDefault();

            if (currentUser == null || !currentUser.SuperUser)
            {
                var errorAlert = new ErrorAlertView
                {
                    Title = "Access Denied",
                    Message = "You do not have the correct permissions to access to this page."
                };

                filterContext.Result = errorAlert.ErrorViewResult;
            }
        }
    }
}
