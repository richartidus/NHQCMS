using System.Reflection;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;
using Ninject;
using Ninject.Web.Common;
using Ninject.Web.Mvc.FilterBindingSyntax;

namespace Nato.Cms.App.Web
{
    /// <summary>
    /// Startup class.
    /// </summary>
    public class MvcApplication : NinjectHttpApplication
    {
        /// <summary>
        /// Called when the application is started.
        /// </summary>
        protected override void OnApplicationStarted()
        {
            base.OnApplicationStarted();
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        /// <summary>
        /// Implementation of the <see cref="NinjectHttpApplication"/> abstract method.
        /// Responsible for loading all the dependency resolver objects required to use the application
        /// </summary>
        /// <returns>Ninject Kernal</returns>
        protected override IKernel CreateKernel()
        {
            var kernal = new StandardKernel();
            kernal.Load(Assembly.GetExecutingAssembly());

            kernal.Bind<CmsDbContext>().To<CmsDbContext>().InRequestScope().WithConstructorArgument("CmsContext");

            kernal.Bind<ILogger>().ToMethod(
                x =>
                {
                    var scope = x.Request.ParentRequest.Service.FullName;
                    var log = new NLogLogger(WebConfigurationManager.AppSettings["LogFolder"], scope);
                    return log;
                });

            kernal.BindFilter<SharePointAuthorizeFilter>(FilterScope.Global, 0);
            kernal.BindFilter<UnhandledExceptionLogFilterAttribute>(FilterScope.Global, 1);
            kernal.BindFilter<GlobalActionLogFilterAttribute>(FilterScope.Global, 2);

            kernal.BindFilter<RequireUserInGroupFilter>(FilterScope.Action, 0)
                .WhenActionMethodHas<RequireUserInGroupAttribute>()
                .WithConstructorArgumentFromActionAttribute<RequireUserInGroupAttribute>(
                    "idProperty",
                    attribute => attribute.IdProperty)
                .WithConstructorArgumentFromActionAttribute<RequireUserInGroupAttribute>(
                    "groupIdSource",
                    attribute => attribute.GroupIdSource)
                .WithConstructorArgumentFromActionAttribute<RequireUserInGroupAttribute>(
                    "requiredRole",
                    attribute => attribute.RequiredRole);

            kernal.BindFilter<RequireGroupPermissionFilter>(FilterScope.Action, 0)
                .WhenActionMethodHas<RequireGroupPermissionAttribute>()
                .WithConstructorArgumentFromActionAttribute<RequireGroupPermissionAttribute>(
                    "requiredPermission",
                    attribute => attribute.RequiredPermission)
                .WithConstructorArgumentFromActionAttribute<RequireGroupPermissionAttribute>(
                    "idProperty",
                    attribute => attribute.IdProperty)
                .WithConstructorArgumentFromActionAttribute<RequireGroupPermissionAttribute>(
                    "groupIdSource",
                    attribute => attribute.GroupIdSource);

            kernal.BindFilter<RequireTdlCatPermissionFilter>(FilterScope.Action, 0)
                .WhenActionMethodHas<RequireTdlCatPermissionAttribute>()
                .WithConstructorArgumentFromActionAttribute<RequireTdlCatPermissionAttribute>(
                    "requiredPermission",
                    attribute => attribute.RequiredPermission);

            kernal.BindFilter<RequireUserInCollaborationFilter>(FilterScope.Action, 0)
                .WhenActionMethodHas<RequireUserInCollaborationAttribute>()
                .WithConstructorArgumentFromActionAttribute<RequireUserInCollaborationAttribute>(
                "collaborationProperty",
                attribute => attribute.CollaborationProperty);

            return kernal;
        }

        /// <summary>
        /// Called when the application request is ending.
        /// </summary>
        protected void Application_EndRequest()
        {
            var context = new HttpContextWrapper(Context);

            // If this is an AJAX request, and it is currently returning 302 Redirect,
            // this actually needs to return 401 Unauthorized for the login page to be correctly displayed.
            if (Context.Response.StatusCode == 302 && context.Request.IsAjaxRequest())
            {
                Context.Response.Clear();
                Context.Response.StatusCode = 401;
            }
        }
    }
}
