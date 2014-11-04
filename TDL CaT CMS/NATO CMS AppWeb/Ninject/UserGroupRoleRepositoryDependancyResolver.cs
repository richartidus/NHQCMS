using Nato.Cms.Data.Repositories;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    public class UserGroupRoleRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IUserGroupRoleRepository>().To<UserGroupRoleRepository>();
        }
    }
}