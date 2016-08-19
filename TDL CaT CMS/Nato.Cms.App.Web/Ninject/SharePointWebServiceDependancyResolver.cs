using Nato.Cms.Domain.Services.SharePointServices;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolved dependency between <see cref="ISharePointWebService"/> and <see cref="SharePointWebService"/>.
    /// </summary>
    public class SharePointWebServiceDependancyResolver : NinjectModule
    {
        /// <summary>
        /// Sets up the binding between the interface and implementation.
        /// </summary>
        public override void Load()
        {
            Bind<ISharePointWebService>().ToMethod(ninjectContext => new SharePointWebService(NinjectBindings.CreateContext()));
        }
    }
}
