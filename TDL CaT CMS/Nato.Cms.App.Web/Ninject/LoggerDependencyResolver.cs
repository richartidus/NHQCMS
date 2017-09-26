using System.Web.Configuration;
using Nato.Cms.Logging;
using Ninject.Activation;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves dependencies for <see cref="ILogger"/>.
    /// </summary>
    public class LoggerDependencyResolver : NinjectModule
    {
        /// <summary>
        /// Sets up the binding between the interfaces and the concrete implementations.
        /// </summary>
        /// <remarks>Must be in request scope, as URLs are different for each request.</remarks>
        public override void Load()
        {
            Bind<ILogger>()
                .ToMethod(BindNLogLogger);
        }

        /// <summary>
        /// Sets up the binding between <see cref="ILogger"/> and <see cref="NLogLogger"/>.
        /// </summary>
        /// <param name="ninjectContext">The context for the injection.</param>
        /// <returns>Logger to be injected.</returns>
        private ILogger BindNLogLogger(IContext ninjectContext)
        {
            var scope = ninjectContext.Request.Service.FullName;
            return new NLogLogger(WebConfigurationManager.AppSettings["LogFolder"], scope);
        }
    }
}
