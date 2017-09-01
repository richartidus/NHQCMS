using System;
using System.IO;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.Routing;
using Nato.Cms.Domain.Services.UrlService;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves dependencies for <see cref="IUrlService"/>.
    /// </summary>
    public class UrlServiceDependencyResolver : NinjectModule
    {
        /// <summary>
        /// Sets up the binding between the interfaces and the concrete implementations.
        /// </summary>
        /// <remarks>Must be in transient scope, as URLs are different for each request.</remarks>
        public override void Load()
        {
            // Since there is not always a HttpContext to use (e.g. Hangfire tasks) manually create the context.
            // See https://stackoverflow.com/a/2032257 for details.
            var httpContext = HttpContext.Current;

            if (httpContext == null)
            {
                var request = new HttpRequest("/", WebConfigurationManager.AppSettings["RootUrl"], string.Empty);
                var response = new HttpResponse(new StringWriter());
                httpContext = new HttpContext(request, response);
            }

            var httpContextBase = new HttpContextWrapper(httpContext);
            var routeData = new RouteData();
            var requestContext = new RequestContext(httpContextBase, routeData);

            Bind<IUrlService>()
                .ToMethod(ninjectContext => new MvcUrlService(
                    new Uri(WebConfigurationManager.AppSettings["RootUrl"]), new UrlHelper(requestContext)))
                .InTransientScope();
        }
    }
}
