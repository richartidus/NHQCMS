using Nato.Cms.Data.NTDLIP.Repositiories;
using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject.NTDLIP
{
    public class PlatformVersionRepositoryDependancyResolver:NinjectModule
    {
        public override void Load()
        {
            Bind<IPlatformVersionRepository>().To<PlatformVersionRepository>();
        }
    }
}