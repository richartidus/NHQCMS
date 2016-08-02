using System.Net;
using System.Web;
using System.Web.Configuration;
using Microsoft.SharePoint.Client;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;
using Ninject;
using Ninject.Activation;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Methods for binding between interfaces and implementations.
    /// </summary>
    public static class NinjectBindings
    {
        /// <summary>
        /// Sets up the binding between <see cref="ILogger"/> and <see cref="NLogLogger"/>.
        /// </summary>
        /// <param name="ninjectContext">The context for the injection.</param>
        /// <returns>Logger to be injected.</returns>
        public static ILogger BindNLogLogger(IContext ninjectContext)
        {
            var scope = ninjectContext.Request.Service.FullName;
            return new NLogLogger(WebConfigurationManager.AppSettings["LogFolder"], scope);
        }

        /// <summary>
        /// Creates a new <see cref="ClientContext"/> using the current users SharePoint cookie.
        /// </summary>
        /// <returns>The created <see cref="ClientContext"/>.</returns>
        public static ClientContext CreateContext()
        {
            // Create kernel and configure logger, since the factory requires it.
            var kernel = new StandardKernel();
            kernel.Bind<ILogger>().ToMethod(BindNLogLogger);

            var sharePointFactory = new SharePointContextFactory(
                (Cookie)HttpContext.Current.Session[SharePointHelper.COOKIE_SESSION_VARIABLE],
                kernel.Get<ILogger>());
            return sharePointFactory.GetSharePointContext();
        }
    }
}