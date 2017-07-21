using System.Diagnostics;
using System.Reflection;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;
using Microsoft.VisualStudio.SharePoint.Designers.Models.Features;

namespace Nato.Cms.SharePointIntegration.Common.BuildTools
{
    /// <summary>
    /// MSBuild task that sets the version of SharePoint features.
    /// </summary>
    public class VersionFeaturesTask : Task
    {
        /// <summary>
        /// Gets or sets the features that will have their version numbers updated.
        /// </summary>
        /// <remarks>Value is set from the MSBuild project configuration (.csproj).</remarks>
        [Required]
        public ITaskItem[] Features { get; set; }

        /// <summary>
        /// Executes the MSBuild task.
        /// </summary>
        /// <returns>True if the build task succeeds.</returns>
        /// <remarks>
        /// Created from an in-line example of versioning in an MSBuild configuration file, found at:
        /// https://blogs.msdn.microsoft.com/sharepointdev/2011/04/28/incrementing-the-feature-version-through-msbuild-phil-hoff/
        /// </remarks>
        public override bool Execute()
        {
            foreach (ITaskItem featureTaskItem in Features)
            {
                var fullPath = featureTaskItem.GetMetadata("FullPath");
                Log.LogMessage(MessageImportance.Normal, string.Format("Feature: {0}", fullPath));
                var feature = FeatureManager.ReadFeature(fullPath);

                var assemblyVersion = Assembly.GetExecutingAssembly().GetName().Version;
                Log.LogMessage(MessageImportance.Normal, string.Format("Setting feature version to: {0}", assemblyVersion));
                feature.Version = assemblyVersion;

                var assemblyInformationalVersion = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).ProductVersion;
                Log.LogMessage(MessageImportance.Normal, string.Format("Setting feature UI version to: {0}", assemblyInformationalVersion));
                feature.UIVersion = assemblyInformationalVersion;

                FeatureManager.WriteFeature(feature, fullPath);
            }

            return true;
        }
    }
}
