using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Ninject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Authorize attribute to require the current user to have Super User permission.
    /// </summary>
    public class RequireSuperUserAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var kernel = new StandardKernel();
            kernel.Bind<CmsDbContext>().To<CmsDbContext>().WithConstructorArgument("CmsContext");

            var currentUser = SystemUser.GetCurrentUser(kernel.Get<MembershipService>(), kernel.Get<ProfileService>(), kernel.Get<UserRepository>(), kernel.Get<AccountRepository>());

            if (!currentUser.SuperUser)
            {
                filterContext.Result = new ViewResult { ViewName = @"~\Views\Shared\AccessDenied.cshtml" };
            }
        }
    }
}