using System.Web.Configuration;
using System.Web.Hosting;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Binds the IImsHeaderLogoService to the ImsHeaderLogoFileSystemService.
    /// </summary>
    public class ImsHeaderLogoServiceDependancyResolver : NinjectModule
    {
        /// <summary>
        /// Configures the IImsHeaderLogoService binding.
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
