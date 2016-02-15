using Nato.Cms.App.Web.Services;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    public class ProfileServiceDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IProfileService>().To<ProfileService>();
        }
    }
}