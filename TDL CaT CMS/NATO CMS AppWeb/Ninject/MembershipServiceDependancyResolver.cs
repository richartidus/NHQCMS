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
