using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    public class MembershipServiceDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IMembershipService>().To<AspMembershipService>();
        }
    }
}