using Nato.Cms.Data.Repositories;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves dependancy injection for the Service repository.
    /// </summary>
    public class ServiceRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IServiceRepository>().To<ServiceRepository>().WithConstructorArgument("CmsContext");
        }
    }
}