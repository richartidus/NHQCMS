using System.Reflection;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Hangfire;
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
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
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

            ConfigureHangfire();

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

        /// <summary>
        /// Configures the settings for Hangfire.
        /// </summary>
        /// <remarks>Hangfire is OWIN based and is actually started in <see cref="HangfireStartup"/>.</remarks>
        private void ConfigureHangfire()
        {
            // Store job configuration in CMS database.
            GlobalConfiguration.Configuration.UseSqlServerStorage("CmsContext");

            // Create a unique Ninject kernel for Hangfire, since it's can't use request based scopes used by the
            // standard kernel.
            var hangfireKernel = new StandardKernel();

            hangfireKernel.Load(Assembly.GetExecutingAssembly());
            hangfireKernel.Bind<CmsDbContext>()
                .ToSelf()
                .InThreadScope()
                .WithConstructorArgument("CmsContext");

            // Assign the kernel to Hangfire.
            GlobalConfiguration.Configuration.UseNinjectActivator(hangfireKernel);
        }
    }
}
