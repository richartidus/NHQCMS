using System.Reflection;
using Nato.Cms.App.Web.Ninject;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;
using Ninject;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Helper methods for working with Ninject
    /// </summary>
    public static class NinjectHelper
    {
        /// <summary>
        /// Gets a Ninject StandardKernel which binds CmsDbContext in a transient scope using "CmsContext" as a constructor argument.
        /// </summary>
        /// <returns>A Ninject StandardKernel which binds CmsDbContext in a transient scope using "CmsContext" as a constructor argument.</returns>
        public static StandardKernel GetDbResolverWithTransientScope()
        {
            var kernel = new StandardKernel();

            kernel.Load(Assembly.GetExecutingAssembly());
            kernel.Bind<CmsDbContext>().To<CmsDbContext>().InTransientScope().WithConstructorArgument("CmsContext");

            kernel.Bind<ILogger>().ToMethod(NinjectBindings.BindNLogLogger);

            return kernel;
        }
    }
}
