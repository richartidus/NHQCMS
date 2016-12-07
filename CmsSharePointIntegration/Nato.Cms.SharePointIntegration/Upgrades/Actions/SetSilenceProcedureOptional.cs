using System;
using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Nato.Cms.SharePointIntegration.Upgrades.Actions
{
    /// <summary>
    /// Upgrade action that sets Silence Procedure fields to be optional on content types.
    /// </summary>
    public class SetSilenceProcedureOptional : IUpgradeAction
    {
        /// <summary>
        /// Performs the upgrade action.
        /// </summary>
        /// <param name="properties">Properties related to the event that triggered the upgrade action.</param>
        /// <param name="parameters">List of parameters to use in the upgrade action.</param>
        public void Upgrade(SPFeatureReceiverProperties properties, IDictionary<string, string> parameters)
        {
            // Get the SharePoint site containing the feature that is being upgraded.
            var siteUpgradingFeature = properties.Feature.Parent as SPSite;

            Console.WriteLine($"Beginning setting Silence Procedure fields to optional in '{siteUpgradingFeature}'...");
            SetSilenceProcedureOptionalOnSiteContentTypes(siteUpgradingFeature.RootWeb);
            Console.WriteLine($"Finished setting Silence Procedure fields to optional in '{siteUpgradingFeature}'.");
        }

        /// <summary>
        /// Sets the Silence Procedure field to optional on site content types.
        /// </summary>
        /// <param name="rootWeb">The root <see cref="SPWeb"/> containing the content types.</param>
        /// <remarks>Also update the field on children of the content types.</remarks>
        private void SetSilenceProcedureOptionalOnSiteContentTypes(SPWeb rootWeb)
        {
            Console.WriteLine($"Setting Silence Procedure field to optional on site content types...");

            // Iterate over all site content types in the root web.
            foreach (SPContentType contentType in rootWeb.ContentTypes)
            {
                // Check if Silence Procedure field exists in content type.
                var silenceProcedureField = contentType.FieldLinks["Silence Procedure"];
                if (silenceProcedureField != null)
                {
                    // Content type has Silence Procedure field. Set to optional and update type, including child types.
                    Console.Write($"Setting Silence Procedure to optional in content type '{contentType.Name}'... ");

                    silenceProcedureField.Required = false;
                    contentType.UpdateIncludingSealedAndReadOnly(true);

                    Console.Write("Done\n");
                }
            }
        }
    }
}
