using System.Net;
using System.Web;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;
using Ninject;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolved dependency between <see cref="ISharePointWebService"/> and <see cref="SharePointWebService"/>.
    /// </summary>
    public class SharePointWebServiceDependancyResolver : NinjectModule
    {
        /// <summary>
        /// Sets up the binding between the interface and implementation.
        /// </summary>
        public override void Load()
        {
            Bind<ISharePointWebService>().ToMethod(ninjectContext => new SharePointWebService(CreateContext()));
        }

        /// <summary>
        /// Creates a new <see cref="ClientContext"/> using the current users SharePoint cookie.
        /// </summary>
        /// <returns>The created <see cref="ClientContext"/>.</returns>
        private static ClientContext CreateContext()
        {
            // Create kernel and configure logger, since the factory requires it.
            var kernel = new StandardKernel();
            kernel.Bind<ILogger>().ToMethod(NinjectBindings.BindNLogLogger);

            var sharePointFactory = new SharePointContextFactory(
                (Cookie)HttpContext.Current.Session[SharePointHelper.COOKIE_SESSION_VARIABLE],
                kernel.Get<ILogger>());
            return sharePointFactory.GetSharePointContext();
        }
    }
}
