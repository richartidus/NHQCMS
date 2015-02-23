using Nato.Cms.Data.NTDLIP.Repositiories;
using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject.NTDLIP
{
    public class PriorityRepositoryDependancyResolver:NinjectModule
    {
        public override void Load()
        {
            Bind<IPriorityRepository>().To<PriorityRepository>();
        }
    }
}