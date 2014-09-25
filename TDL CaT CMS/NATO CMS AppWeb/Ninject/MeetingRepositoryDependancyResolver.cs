using Nato.Cms.Data.Repositories;
using Ninject.Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Dependency resolver for meeting repository 
    /// </summary>
    public class MeetingRepositoryDependancyResolver:NinjectModule
    {
        public override void Load()
        {
            Bind<IMeetingRepository>().To<MeetingRepository>();
        }
    }
}