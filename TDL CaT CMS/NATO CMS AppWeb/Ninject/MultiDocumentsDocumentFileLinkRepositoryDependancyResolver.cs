using Nato.Cms.Data.Repositories;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    public class MultiDocumentsDocumentFileLinkRepositoryDependancyResolver:NinjectModule
    {
        public override void Load()
        {
            Bind<IMultiDocumentsDocumentFileLinkRepository>().To<MultiDocumentsDocumentFileLinkRepository>();
        }
    }
}