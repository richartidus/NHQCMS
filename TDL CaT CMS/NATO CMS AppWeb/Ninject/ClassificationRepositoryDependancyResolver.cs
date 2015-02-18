using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves dependency injection for the Classification repository.
    /// </summary>
    public class ClassificationRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IClassificationRepository>().To<ClassificationRepository>();
        }
    }
}