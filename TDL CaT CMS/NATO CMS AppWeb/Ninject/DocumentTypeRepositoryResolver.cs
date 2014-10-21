using Nato.Cms.Data.Repositories;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    public class DocumentTypeRepositoryResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IDocumentTypeRepository>().To<DocumentTypeRepository>();
        }
    }
}