using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Ninject.Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Ninject
{
    public class MeetingActionItemRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IMeetingActionItemRepository>().To<MeetingActionItemRepository>();
        }
    }
}