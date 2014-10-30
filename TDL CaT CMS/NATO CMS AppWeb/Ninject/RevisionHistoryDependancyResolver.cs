using Nato.Cms.Data.Repositories;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    public class RevisionHistoryDependancyResolver:NinjectModule
    {
        public override void Load()
        {
            Bind<IRevisionHistoryRepository>().To<RevisionHistoryRepository>();
        }
    }
}