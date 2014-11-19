using Nato.Cms.App.Web.Services;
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