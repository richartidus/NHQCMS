using Nato.Cms.Data.NTDLIP.Repositiories;
using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject.NTDLIP
{
    public class DataLinkImplementationPriorityRepositoryDependancyResolver:NinjectModule
    {
        public override void Load()
        {
            Bind<IDataLinkImplementationPriorityRepository>().To<DataLinkImplementationPriorityRepository>();
        }
    }
}