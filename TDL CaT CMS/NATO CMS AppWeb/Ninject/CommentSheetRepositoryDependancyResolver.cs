using Nato.Cms.Data.Repositories;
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