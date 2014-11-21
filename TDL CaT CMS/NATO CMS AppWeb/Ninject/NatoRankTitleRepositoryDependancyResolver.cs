using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves dependancy injection for the NatoRankTitle repository.
    /// </summary>
    public class NatoRankTitleRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<INatoRankTitleRepository>().To<NatoRankTitleRepository>().WithConstructorArgument("CmsContext");
        }
    }
}