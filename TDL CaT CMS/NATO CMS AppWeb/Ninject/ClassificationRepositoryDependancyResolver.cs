using Nato.Cms.Data.Repositories;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves dependancy injection for the Classification repository.
    /// </summary>
    public class ClassificationRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IClassificationRepository>().To<ClassificationRepository>();//.WithConstructorArgument("CmsContext");
        }
    }
}