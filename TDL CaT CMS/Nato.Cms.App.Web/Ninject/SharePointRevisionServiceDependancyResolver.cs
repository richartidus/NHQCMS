using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Logging;
using Ninject;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolved dependency between <see cref="IDocumentRevisionService"/> and <see cref="SharePointDocumentRevisionService"/>.
    /// </summary>
    public class SharePointRevisionServiceDependancyResolver : NinjectModule
    {
        /// <summary>
        /// Sets up the binding between the interface and implementation.
        /// </summary>
        public override void Load()
        {
            var kernel = new StandardKernel();

            kernel.Bind<ILogger>().ToMethod(NinjectBindings.BindNLogLogger);
            kernel.Bind<CmsDbContext>().To<CmsDbContext>().InTransientScope().WithConstructorArgument("CmsContext");

            var logger = kernel.Get<ILogger>();
            var cmsContext = kernel.Get<CmsDbContext>();
            var unitOfWork = new UnitOfWork(cmsContext);

            Bind<IDocumentRevisionService>().ToMethod(ninjectContext => new SharePointDocumentRevisionService(NinjectBindings.CreateContext(), unitOfWork, logger));
        }
    }
}
