using System.Web.Configuration;
using System.Web.Hosting;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves dependencies for <see cref="IImsHeaderLogoFileService"/>.
    /// </summary>
    public class ImsHeaderLogoFileServiceDependencyResolver : NinjectModule
    {
        /// <summary>
        /// Sets up the binding between the interfaces and the concrete implementations.
        /// </summary>
        public override void Load()
        {
            var imsHeaderLogoFolderRelativePath = WebConfigurationManager.AppSettings["ImsHeaderLogoRelativeFolder"];
            var imsHeaderLogoFolderFullPath = HostingEnvironment.MapPath(imsHeaderLogoFolderRelativePath);

            Bind<IImsHeaderLogoFileService>()
                .To<ImsHeaderLogoFileSystemService>()
                .WithConstructorArgument("imsHeaderLogoPath", imsHeaderLogoFolderFullPath);
        }
    }
}
