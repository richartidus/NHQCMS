using System.Web.Configuration;
using System.Web.Hosting;
using Nato.Cms.Domain.Services.GroupLogoService;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves dependencies for <see cref="IGroupLogoService"/>.
    /// </summary>
    public class GroupLogoServiceDependencyResolver : NinjectModule
    {
        /// <summary>
        /// Sets up the binding between the interfaces and the concrete implementations.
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
