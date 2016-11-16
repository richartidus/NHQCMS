using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint;
using Nato.Cms.SharePointIntegration.Upgrades;

namespace Nato.Cms.SharePointIntegration.Features.CmsIntegrationDgwmFeature
{
    /// <summary>
    /// This class handles events raised during feature activation, deactivation, installation, uninstallation, and
    /// upgrade.
    /// </summary>
    /// <remarks>
    /// The GUID attached to this class may be used during packaging and should not be modified.
    /// </remarks>
    [Guid("400581e4-aac5-4648-aeac-2fdbf1397fb7")]
    public class CmsIntegrationDgwmFeatureEventReceiver : SPFeatureReceiver
    {
        /// <summary>
        /// Event receiver for when a feature is being upgraded.
        /// </summary>
        /// <param name="properties">Properties related to the instance of the event being triggered.</param>
        /// <param name="upgradeActionName">
        /// Name of the upgrade action to be performed (specified via CmsIntegrationDgwmFeature.Template.xml).
        /// </param>
        /// <param name="parameters">
        /// List of parameters to pass to the upgrade action (specified via CmsIntegrationDgwmFeature.Template.xml).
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
