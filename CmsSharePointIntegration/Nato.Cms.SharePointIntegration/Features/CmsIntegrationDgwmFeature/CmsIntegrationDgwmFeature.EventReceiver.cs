using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Nato.Cms.SharePointIntegration.Upgrades;
using System.Collections.Generic;

namespace Nato.Cms.SharePointIntegration.Features.CmsIntegrationDgwmFeature
{
    /// <summary>
    /// This class handles events raised during feature activation, deactivation, installation, uninstallation, and upgrade.
    /// </summary>
    /// <remarks>
    /// The GUID attached to this class may be used during packaging and should not be modified.
    /// </remarks>
    [Guid("8e3db3f5-25c9-42a8-8509-72d798b7c632")]
    public class CmsIntegrationDgwmFeatureEventReceiver : SPFeatureReceiver
    {
        /// <summary>
        /// Event receiver for when a feature is being upgraded.
        /// </summary>
        /// <param name="properties">Properties related to the instance of the event being triggered.</param>
        /// <param name="upgradeActionName">
        /// Name of the upgrade action to be performed (specified via CmsIntegrationSiteFeature.Template.xml).
        /// </param>
        /// <param name="parameters">
        /// List of parameters to pass to the upgrade action (specified via CmsIntegrationSiteFeature.Template.xml).
        /// </param>
        public override void FeatureUpgrading(
            SPFeatureReceiverProperties properties,
            string upgradeActionName,
            IDictionary<string, string> parameters)
        {
            Console.WriteLine($"Beginning upgrade action '{upgradeActionName}'...");

            UpgradeActionFactory
                .GetUpgradeAction(upgradeActionName)
                .Upgrade(properties, parameters);

            Console.WriteLine($"Completed upgrade action '{upgradeActionName}'.");
        }
    }
}
