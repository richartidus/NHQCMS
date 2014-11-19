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
    public class RequireSuperUserAttribute : ActionFilterAttribute
    {
        public string Group { get; set; }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var kernel = new StandardKernel();
            kernel.Bind<CmsDbContext>().To<CmsDbContext>().WithConstructorArgument("CmsContext");

            var currentUser = SystemUser.GetCurrentUser(kernel.Get<MembershipService>(), kernel.Get<ProfileService>(), kernel.Get<UserRepository>(), kernel.Get<AccountRepository>());

            if (!currentUser.SuperUser)
            {
                var controller = (AdministratorController)filterContext.Controller;
                controller.Session.Add("Error", "The requested page requires Super User permissions.");
                filterContext.Result = controller.RedirectToAction("Error", "Home");
            }
        }
    }
}