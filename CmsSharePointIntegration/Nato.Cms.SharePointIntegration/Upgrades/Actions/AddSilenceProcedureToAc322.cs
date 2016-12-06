using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.SharePoint;
using System.Diagnostics;

namespace Nato.Cms.SharePointIntegration.Upgrades.Actions
{
    public class AddSilenceProcedureToAc322 : IUpgradeAction
    {
        public void Upgrade(SPFeatureReceiverProperties properties, IDictionary<string, string> parameters)
        {
            Debugger.Launch();

            // Get the SharePoint site containing the feature that is being upgraded.
            var siteUpgradingFeature = properties.Feature.Parent as SPSite;

            Console.WriteLine($"Beginning adding SilenceProcedure fields to Ac322 Document content type in '{siteUpgradingFeature}'...");

            AddSilenceProcedureToAc322SiteContentTypes(siteUpgradingFeature.RootWeb);

            Console.WriteLine($"Finished adding SilenceProcedure fields to Ac322 Document content type in '{siteUpgradingFeature}'.");
        }

        /// <summary>
        /// Adds the SilenceProcedure field to AC322 site content types.
        /// </summary>
        /// <param name="rootWeb">The root <see cref="SPWeb"/> containing the content types.</param>
        /// <remarks>Also add the field on children of the content types.</remarks>
        private void AddSilenceProcedureToAc322SiteContentTypes(SPWeb rootWeb)
        {
            Console.WriteLine($"Adding SilenceProcedure field to Ac322 Document content type...");

            var silenceProcedureField = rootWeb.Fields["Silence Procedure"];
            var silenceProcedureFieldLink = new SPFieldLink(silenceProcedureField);

            var ac322DocumentContentType = rootWeb.ContentTypes["Ac322 Document"];
            ac322DocumentContentType.FieldLinks.Add(silenceProcedureFieldLink);
            ac322DocumentContentType.UpdateIncludingSealedAndReadOnly(true);

            Console.WriteLine($"Finished adding SilenceProcedure field to Ac322 Document content type...");
        }
    }
}
