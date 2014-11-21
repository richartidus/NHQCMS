using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    public class MovementRepositoryDependancyResolver:NinjectModule
    {
        public override void Load()
        {
            Bind<IMovementRepository>().To<MovementRepository>();
        }
    }
}