using System.Web;
using System.Web.Mvc;
using Nato.Cms.Domain.Services.UrlService;
using Ninject.Modules;
using Ninject.Web.Common;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves dependencies for the IUrlService interface.
    /// </summary>
    public class UrlServiceDependencyResolver : NinjectModule
    {
        /// <summary>
        /// Binds <see cref="IUrlService"/> parameters to <see cref="MvcUrlService"/>.
        /// </summary>
        /// <remarks>
        /// Must be InRequestScope since URLs are different for each request.
        /// </remarks>
        public override void Load()
        {
            Bind<IUrlService>()
                .ToMethod(ninjectContext =>
                    new MvcUrlService(new UrlHelper(HttpContext.Current.Request.RequestContext), HttpContext.Current.Request.Url))
                .InRequestScope();
        }
    }
}
