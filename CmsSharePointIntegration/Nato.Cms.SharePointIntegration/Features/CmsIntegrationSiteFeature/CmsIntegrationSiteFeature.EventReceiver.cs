using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint;
using Nato.Cms.SharePointIntegration.Upgrades;

namespace Nato.Cms.SharePointIntegration.Features.CmsIntegrationSiteFeature
{
    /// <summary>
    /// This class handles events raised during feature activation, deactivation, installation, uninstallation, and
    /// upgrade.
    /// </summary>
    /// <remarks>
    /// The GUID attached to this class may be used during packaging and should not be modified.
    /// </remarks>
    [Guid("34a4a51e-59fd-40c6-a398-9e5bed3971d9")]
    public class CmsIntegrationSiteFeatureEventReceiver : SPFeatureReceiver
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
