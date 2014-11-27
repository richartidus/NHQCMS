using Nato.Cms.Data.Repositories;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    public class AccountRejectionRepositoryDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IAccountRejectionRepository>().To<AccountRejectionRepository>();
        }
    }
}