using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves dependency between <see cref="IUserService"/> and <see cref="UserService"/>.
    /// </summary>
    public class UserServiceResolver : NinjectModule
    {
        /// <summary>
        /// Sets up the binding between the interface and the implementation.
        /// </summary>
        public override void Load()
        {
            Bind<IUserService>().To<UserService>();
        }
    }
}