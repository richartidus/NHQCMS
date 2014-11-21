using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves dependancy injection for the Releasability repository.
    /// </summary>
    public class ReleasabilityRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IReleasabilityRepository>().To<ReleasabilityRepository>().WithConstructorArgument("CmsContext");
        }
    }
}