using System.Web;
using System.Web.Mvc;
using Nato.Cms.Domain.Services.UrlService;
using Ninject.Modules;
using Ninject.Web.Common;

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
        /// <remarks>Must be in request scope, as URLs are different for each request.</remarks>
        public override void Load()
        {
            Bind<IUrlService>()
                .ToMethod(ninjectContext =>
                    new MvcUrlService(new UrlHelper(HttpContext.Current.Request.RequestContext), HttpContext.Current.Request.Url))
                .InRequestScope();
        }
    }
}
