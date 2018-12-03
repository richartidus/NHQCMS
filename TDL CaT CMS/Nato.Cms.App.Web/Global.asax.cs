using System;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Nato.Cms.App.Web.App_Start;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.Domain.Repositories;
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
            MvcHandler.DisableMvcResponseHeader = true;
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            HangfireBootstrapper.Instance.Start();
        }

      /// <summary>
      /// Removes server header.
      /// </summary>
      /// <param name="sender">http application object.</param>
      /// <param name="e">events data.</param>
        protected void Application_PreSendRequestHeaders(object sender, EventArgs e)
        {
            var app = sender as HttpApplication;
            if (app != null &&
                app.Context != null)
            {
                app.Context.Response.Headers.Remove("Server");
            }
        }

        /// <summary>
        /// Called when the application is stopped.
        /// </summary>
        protected override void OnApplicationStopped()
        {
            base.OnApplicationStopped();
            HangfireBootstrapper.Instance.Stop(true);
        }

        /// <summary>
        /// Implementation of the <see cref="NinjectHttpApplication"/> abstract method.
        /// Responsible for loading all the dependency resolver objects required to use the application.
        /// </summary>
        /// <returns>Ninject Kernal</returns>
        protected override IKernel CreateKernel()
        {
            var kernal = new StandardKernel();

            // Load the dependency resolvers with this assembly.
            kernal.Load(Assembly.GetExecutingAssembly());

            // Bind the database context using request scope.
            kernal.Bind<CmsDbContext>()
                .ToSelf()
                .InRequestScope()
                .WithConstructorArgument("CmsContext");

            // Bind the global attribute filters.
            kernal.BindFilter<SharePointAuthorizeAttribute>(FilterScope.Global, 0);
            kernal.BindFilter<UnhandledExceptionLogFilterAttribute>(FilterScope.Global, 1);
            kernal.BindFilter<GlobalActionLogFilterAttribute>(FilterScope.Global, 2);

            return kernal;
        }

        /// <summary>
        /// Called when the application request is ending.
        /// </summary>
        protected void Application_EndRequest()
        {
            var context = new HttpContextWrapper(Context);

            // this code will mark the forms authentication cookie and the
            // session cookie as Secure.
            if (Response.Cookies.Count > 0)
            {
                foreach (var cookieName in Response.Cookies.AllKeys)
                {
                    if (cookieName == System.Web.Security.FormsAuthentication.FormsCookieName ||
                        cookieName.ToLower() == "asp.net_sessionid")
                    {
                        Response.Cookies[cookieName].Secure = true;
                    }
                }
            }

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
