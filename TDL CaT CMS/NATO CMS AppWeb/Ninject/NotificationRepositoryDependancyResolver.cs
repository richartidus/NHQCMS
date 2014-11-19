using Nato.Cms.Data.Repositories;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    public class NotificationRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<INotificationRepository>().To<NotificationRepository>();
        }
    }
}