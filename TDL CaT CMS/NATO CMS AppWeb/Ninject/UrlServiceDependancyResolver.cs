using System.Web;
using System.Web.Configuration;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.UrlService;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves dependencies for the IUrlService interface.
    /// </summary>
    public class UrlServiceDependencyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IUrlService>()
                .To<MvcUrlService>()
                .WithConstructorArgument(HttpContext.Current);
        }
    }
}