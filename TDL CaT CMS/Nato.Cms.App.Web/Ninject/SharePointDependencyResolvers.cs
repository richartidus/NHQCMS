using System.Net;
using System.Web;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;
using Ninject;
using Ninject.Modules;
using Ninject.Web.Common;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves SharePoint Context reliant dependencies between interfaces and concrete implementations.
    /// </summary>
    public class SharePointDependencyResolvers : NinjectModule
    {
        /// <summary>
        /// Sets up the binding between the interface and implementation.
        /// </summary>
        /// <remarks>Must be in request scope, as <see cref="HttpContext"/> is required to capture session cookie.</remarks>
        public override void Load()
        {
            Bind<ClientContext>()
                .ToMethod(ninjectContext => CreateContext())
                .InRequestScope();

            Bind<IDocumentRevisionService>()
                .To<SharePointDocumentRevisionService>()
                .InRequestScope();
            Bind<ISharePointWebService>()
                .To<SharePointWebService>()
                .InRequestScope();
        }

        /// <summary>
        /// Creates a new <see cref="ClientContext"/> using the current users SharePoint cookie.
        /// </summary>
        /// <returns>The created <see cref="ClientContext"/>.</returns>
        private ClientContext CreateContext()
        {
            var clientContext = default(ClientContext);
            if (HttpContext.Current != null)
            {
                var sharePointFactory = new SharePointContextFactory(
                    (Cookie)HttpContext.Current.Session[SharePointHelper.COOKIE_SESSION_VARIABLE],
                    Kernel.Get<ILogger>());

                clientContext = sharePointFactory.GetSharePointContext();
            }

            return clientContext;
        }
    }
}
