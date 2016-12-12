using System;
using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Nato.Cms.SharePointIntegration.Upgrades.Actions
{
    /// <summary>
    /// Upgrade action that adds the Silence Procedure field to the Ac322 Document content type.
    /// </summary>
    public class AddSilenceProcedureToAc322 : IUpgradeAction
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

            Console.WriteLine($"Beginning adding Silence Procedure fields to Ac322 Document content type in '{siteUpgradingFeature}'...");
            AddSilenceProcedureToAc322SiteContentTypes(siteUpgradingFeature.RootWeb);
            Console.WriteLine($"Finished adding Silence Procedure fields to Ac322 Document content type in '{siteUpgradingFeature}'.");
        }

        /// <summary>
        /// Adds the SilenceProcedure field to AC322 site content type.
        /// </summary>
        /// <param name="rootWeb">The root <see cref="SPWeb"/> containing the content types.</param>
        /// <remarks>Also add the field on children of the content types.</remarks>
        private void AddSilenceProcedureToAc322SiteContentTypes(SPWeb rootWeb)
        {
            Console.WriteLine($"Adding Silence Procedure field to Ac322 Document content type...");

            var silenceProcedureField = rootWeb.Fields["Silence Procedure"];
            var silenceProcedureFieldLink = new SPFieldLink(silenceProcedureField);

            var ac322DocumentContentType = rootWeb.ContentTypes["Ac322 Document"];
            ac322DocumentContentType.FieldLinks.Add(silenceProcedureFieldLink);
            ac322DocumentContentType.UpdateIncludingSealedAndReadOnly(true);

            Console.WriteLine($"Finished adding Silence Procedure field to Ac322 Document content type...");
        }
    }
}
