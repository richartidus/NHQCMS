using Nato.Cms.Data.Repositories;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    public class MovementHistoryDependancyResolver:NinjectModule
    {
        public override void Load()
        {
            Bind<IMovementHistoryRepository>().To<MovementHistoryRepository>();
        }
    }
}