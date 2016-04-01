using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Ninject;

namespace Nato.Cms.App.Web.Filters
{
    public class RequireUserIsCurrentAttribute : AuthorizeAttribute
    {
        /// <summary>
        /// Constructor which prepares the attribute.
        /// </summary>
        /// <param name="userIdProperty">The name of the property containing the ID of the group the user needs to be in.</param>
        public RequireUserIsCurrentAttribute(string userIdProperty)
        {
            UserIdProperty = userIdProperty;
        }

        /// <summary>
        /// The name of the property containing the database ID of the user the user needs to be.
        /// </summary>
        public string UserIdProperty { get; set; }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var userId = Convert.ToInt32(filterContext.Controller.ValueProvider.GetValue(UserIdProperty).AttemptedValue);

            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();

            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(filterContext.HttpContext.User.Identity.Name);

            if (currentUser.Id != userId)
            {
                var errorAlert = new ErrorAlertView
                {
                    Title = "Access Denied",
                    Message = "You do not have permission to view this page."
                };

                filterContext.Result = errorAlert.ErrorViewResult;
            }
        }
    }
}
