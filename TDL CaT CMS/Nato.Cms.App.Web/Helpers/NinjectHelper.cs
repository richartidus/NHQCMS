using System.Reflection;
using Nato.Cms.Domain.Repositories;
using Ninject;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Helper methods for working with Ninject
    /// </summary>
    public static class NinjectHelper
    {
        /// <summary>
        /// Generates a <see cref="StandardKernel"/> to resolve dependencies with.
        /// </summary>
        /// <returns>A populated <see cref="StandardKernel"/>.</returns>
        public static StandardKernel GetDbResolverWithTransientScope()
        {
            var kernel = new StandardKernel();

            // Load the dependency resolvers with this assembly.
            kernel.Load(Assembly.GetExecutingAssembly());

            // Bind the database context using transient scope.
            kernel.Bind<CmsDbContext>()
                .ToSelf()
                .InTransientScope()
                .WithConstructorArgument("CmsContext");

            return kernel;
        }
    }
}
