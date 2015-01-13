using Nato.Cms.Data.Repositories;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    public class AgendaItemRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IAgendaItemRepository>().To<AgendaItemRepository>();
        }
    }
}