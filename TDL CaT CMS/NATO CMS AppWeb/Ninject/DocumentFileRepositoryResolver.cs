

using Nato.Cms.Data.Repositories;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    public class DocumentFileRepositoryResolver:NinjectModule
    {
        public override void Load()
        {
            Bind<IDocumentFileRepository>().To<DocumentFileRepository>();
        }
    }
}