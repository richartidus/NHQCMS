using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Domain.Services;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    public class NotificationServiceDependancyResolver:NinjectModule
    {
        public override void Load()
        {
            Bind<INotificationService>().To<NotificationService>();
        }
    }
}