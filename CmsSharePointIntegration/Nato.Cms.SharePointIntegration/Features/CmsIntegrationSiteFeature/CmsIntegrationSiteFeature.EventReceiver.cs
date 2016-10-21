using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint;
using System.Collections.Generic;

namespace Nato.Cms.SharePointIntegration.Features.CmsIntegrationSiteFeature
{
    /// <summary>
    /// This class handles events raised during feature activation, deactivation, installation, uninstallation, and upgrade.
    /// </summary>
    /// <remarks>
    /// The GUID attached to this class may be used during packaging and should not be modified.
    /// </remarks>

    [Guid("9784c757-5741-448b-a0dd-73da6775db33")]
    public class CmsIntegrationSiteFeatureEventReceiver : SPFeatureReceiver
    {
        // Uncomment the method below to handle the event raised after a feature has been activated.

        //public override void FeatureActivated(SPFeatureReceiverProperties properties)
        //{
        //}


        // Uncomment the method below to handle the event raised before a feature is deactivated.

        //public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
        //{
        //}


        // Uncomment the method below to handle the event raised after a feature has been installed.

        //public override void FeatureInstalled(SPFeatureReceiverProperties properties)
        //{
        //}


        // Uncomment the method below to handle the event raised before a feature is uninstalled.

        //public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
        //{
        //}

        // Uncomment the method below to handle the event raised when a feature is upgrading.

        public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, System.Collections.Generic.IDictionary<string, string> parameters)
        {
            var siteUpgradingFeature = properties.Feature.Parent as SPSite;

            var listsToUpdate = new List<SPList>();

            foreach (SPWeb web in siteUpgradingFeature.AllWebs)
            {
                foreach (SPList list in web.Lists)
                {
                    if ((int)list.BaseTemplate == 15001 || (int)list.BaseTemplate == 15002)
                    {
                        listsToUpdate.Add(list);
                    }
                }
            }

            foreach (SPList listToUpdate in listsToUpdate)
            {
                Console.Write("Updating Addressee field in list: " + listToUpdate.DefaultViewUrl + "... ");

                var addresseeField = listToUpdate.Fields["Addressee"];
                addresseeField.Required = false;
                addresseeField.Update();

                Console.Write("Done\n");
            }
        }
    }
}
