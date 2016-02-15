using System.Web.Configuration;
using System.Web.Hosting;
using Nato.Cms.Domain.Services.GroupLogoService;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Binds the IGroupLogoService to the GroupLogoFileSystemService.
    /// </summary>
    public class GroupLogoServiceDependancyResolver : NinjectModule
    {
        /// <summary>
        /// Configures the IGroupLogoService binding.
        /// </summary>
        public override void Load()
        {
            var groupLogoFolderRelativePath = WebConfigurationManager.AppSettings["GroupLogoRelativeFolder"];
            var groupLogoFolderFullPath = HostingEnvironment.MapPath(groupLogoFolderRelativePath);

            Bind<IGroupLogoService>()
                .To<GroupLogoFileSystemService>()
                .WithConstructorArgument("groupLogoPath", groupLogoFolderFullPath);
        }
    }
}
