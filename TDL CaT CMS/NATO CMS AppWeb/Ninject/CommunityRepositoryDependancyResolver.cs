using Nato.Cms.Data.Repositories;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves dependancy for the CommunityRepository
    /// </summary>
    public class CommunityRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<ICommunityRepository>().To<CommunityRepository>();//.WithConstructorArgument("CmsContext");
        }
    }
}