using Ninject.Modules;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;

namespace Nato.Cms.App.Web.Ninject
{
    public class AgendaReferencesRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IAgendaReferenceRepository>().To<AgendaReferenceRepository>();
        }
    }
}