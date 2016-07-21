using System.Web.Configuration;
using Nato.Cms.Logging;
using Ninject.Activation;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Methods for binding between interfaces and implementations.
    /// </summary>
    public static class NinjectBindings
    {
        /// <summary>
        /// Sets up the binding between <see cref="ILogger"/> and <see cref="NLogLogger"/>.
        /// </summary>
        /// <param name="ninjectContext">The context for the injection.</param>
        /// <returns>Logger to be injected.</returns>
        public static ILogger BindNLogLogger(IContext ninjectContext)
        {
            var scope = ninjectContext.Request.Service.FullName;
            return new NLogLogger(WebConfigurationManager.AppSettings["LogFolder"], scope);
        }
    }
}