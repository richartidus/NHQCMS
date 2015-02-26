using Nato.Cms.Data.NTDLIP.Repositiories;
using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject.NTDLIP
{
    public class ServiceRepositoryDependancyResolver:NinjectModule
    {
        public override void Load()
        {
            Bind<IServiceRepository>().To<ServiceRepository>();
        }
    }
}