using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.SharePoint;

namespace Nato.Cms.SharePointIntegration.Upgrades.Actions
{
    class SetSilenceProcedureOptional : IUpgradeAction
    {
        public void Upgrade(SPFeatureReceiverProperties properties, IDictionary<string, string> parameters)
        {
            // Get the SharePoint site containing the feature that is being upgraded.
            var siteUpgradingFeature = properties.Feature.Parent as SPSite;

            Console.WriteLine($"Beginning setting SilenceProcedure fields to optional in '{siteUpgradingFeature}'...");

            SetSilenceProcedureOptionalOnSiteContentTypes(siteUpgradingFeature.RootWeb);

            Console.WriteLine($"Finished setting SilenceProcedure fields to optional in '{siteUpgradingFeature}'.");
        }

        /// <summary>
        /// Sets the SilenceProcedure field to optional on site content types.
        /// </summary>
        /// <param name="rootWeb">The root <see cref="SPWeb"/> containing the content types.</param>
        /// <remarks>Also update the field on children of the content types.</remarks>
        private void SetSilenceProcedureOptionalOnSiteContentTypes(SPWeb rootWeb)
        {
            Console.WriteLine($"Setting SilenceProcedure field to optional on site content types...");

            // Iterate over all site content types in the root web.
            foreach (SPContentType contentType in rootWeb.ContentTypes)
            {
                // Check if SilenceProcedure field exists in content type.
                var silenceProcedureField = contentType.FieldLinks["SilenceProcedure"];
                if (silenceProcedureField != null)
                {
                    // Content type has SilenceProcedure field. Set to optional and update type, including child types.
                    Console.Write($"Setting SilenceProcedure to optional in content type '{contentType.Name}'... ");

                    silenceProcedureField.Required = false;
                    contentType.UpdateIncludingSealedAndReadOnly(true);

                    Console.Write("Done\n");
                }
            }
        }
    }
}
