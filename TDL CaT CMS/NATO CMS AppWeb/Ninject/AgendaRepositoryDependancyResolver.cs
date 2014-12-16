using Nato.Cms.Data.Repositories;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    public class AgendaRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IAgendaRepository>().To<AgendaRepository>();
        }
    }
}