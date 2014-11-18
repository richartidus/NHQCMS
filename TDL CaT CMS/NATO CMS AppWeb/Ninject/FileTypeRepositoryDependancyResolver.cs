using Nato.Cms.Data.Repositories;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    public class FileTypeRepositoryDependancyResolver:NinjectModule
    {
        public override void Load()
        {
            Bind<IFileTypeRepository>().To<FileTypeRepository>();
        }
    }
}