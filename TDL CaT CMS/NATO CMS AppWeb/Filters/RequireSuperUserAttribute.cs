using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Ninject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.Domain.Services.MembershipService;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Authorize attribute to require the current user to have Super User permission.
    /// </summary>
    public class RequireSuperUserAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();

            var currentUser = SystemUser.GetCurrentUser(kernel.Get<IMembershipService>(), kernel.Get<IProfileService>(), kernel.Get<IUserRepository>(), kernel.Get<IAccountRepository>());
            
            if (!currentUser.SuperUser)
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