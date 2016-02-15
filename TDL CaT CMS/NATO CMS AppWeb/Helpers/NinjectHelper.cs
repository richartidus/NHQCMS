using Nato.Cms.Data;
using Ninject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Helper methods for working with Ninject
    /// </summary>
    static public class NinjectHelper
    {
        /// <summary>
        /// Gets a Ninject StandardKernel which binds CmsDbContext in a transient scope using "CmsContext" as a constructor argument.
        /// </summary>
        /// <returns>A Ninject StandardKernel which binds CmsDbContext in a transient scope using "CmsContext" as a constructor argument.</returns>
        static public StandardKernel GetDbResolverWithTransientScope()
        {
            var kernel = new StandardKernel();

            kernel.Load(Assembly.GetExecutingAssembly());
            kernel.Bind<CmsDbContext>().To<CmsDbContext>().InTransientScope().WithConstructorArgument("CmsContext");

            return kernel;
        }
    }
}