using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    public class CommentSheetRepositoryDependancyResolver:NinjectModule
    {
        public override void Load()
        {
            Bind<ICommentSheetRepository>().To<CommentSheetRepository>();
        }
    }
}