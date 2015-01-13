using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    public class SectionHeaderRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<ISectionHeaderRepository>().To<SectionHeaderRepository>();
        }
    }
}