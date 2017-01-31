using Nato.Cms.Domain.Services.DocumentService.FileStates;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolved dependency between <see cref="IMissingFileService"/> and <see cref="MissingFileService"/>.
    /// </summary>
    public class MissingFileServiceDependancyResolver : NinjectModule
    {
        /// <summary>
        /// Sets up the binding between the interface and implementation.
        /// </summary>
        public override void Load()
        {
            Bind<IMissingFileService>().To<MissingFileService>();
        }
    }
}
