using System;
using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Nato.Cms.SharePointIntegration.Upgrades.Actions
{
    /// <summary>
    /// Upgrade action that adds the HeaderLogo field to the Ac322Document content type.
    /// </summary>
    public class AddAc322HeaderLogo : IUpgradeAction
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

            Console.WriteLine($"Beginning adding HeaderLogo field to Ac322Document content type in '{siteUpgradingFeature}'...");

            AddHeaderLogoToAc322SiteContentTypes(siteUpgradingFeature.RootWeb);
            AddHeaderLogoToLists(siteUpgradingFeature.AllWebs);

            Console.WriteLine($"Finished adding HeaderLogo field to Ac322Document content type in '{siteUpgradingFeature}'.");
        }

        /// <summary>
        /// Adds HeaderLogo to the Ac322Document site content type.
        /// </summary>
        /// <param name="rootWeb">The root <see cref="SPWeb"/> containing the content type.</param>
        private void AddHeaderLogoToAc322SiteContentTypes(SPWeb rootWeb)
        {
            const string headerLogoFieldId = "92917e65-1972-4d07-bb2b-eaa3e86dfbb8";
            const string ac322DocumentContentTypeName = "AC322 Document";

            Console.WriteLine($"Adding HeaderLogo field to {ac322DocumentContentTypeName} site content type...");

            // Find the HeaderLogo field to add to the content type.
            var headerLogoField = rootWeb.Fields[new Guid(headerLogoFieldId)];
            var headerLogoFieldLink = new SPFieldLink(headerLogoField);

            // Add the field link to the content type.
            var ac322ContentType = rootWeb.ContentTypes[ac322DocumentContentTypeName];
            ac322ContentType.FieldLinks.Add(headerLogoFieldLink);
            ac322ContentType.UpdateIncludingSealedAndReadOnly(true);
        }

        /// <summary>
        /// Adds the HeaderLogo field to all lists.
        /// </summary>
        /// <param name="allWebs">
        /// Collection of all <see cref="SPWeb"/>s within the site the feature being upgraded is in.
        /// </param>
        /// <remarks>Only updates the PublishedRevisions and DraftRevisions lists.</remarks>
        private void AddHeaderLogoToLists(IEnumerable<SPWeb> allWebs)
        {
            // Set the IDs of the list templates that need to be upgraded.
            const int draftRevisionsListTemplateId = 15001;
            const int publishedRevisionsListTemplateId = 15002;

            Console.WriteLine("Adding HeaderLogo to lists...");

            // Create list to hold SharePoint lists that need to be upgraded.
            var listsToUpdate = new List<SPList>();

            // Iterate over all lists in all webs to find the lists that need to be upgraded.
            foreach (SPWeb web in allWebs)
            {
                foreach (SPList list in web.Lists)
                {
                    if ((int)list.BaseTemplate == draftRevisionsListTemplateId
                        || (int)list.BaseTemplate == publishedRevisionsListTemplateId)
                    {
                        listsToUpdate.Add(list);
                    }
                }
            }

            // Iterate over the lists that need to be upgraded.
            foreach (SPList list in listsToUpdate)
            {
                Console.Write($"Adding HeaderLogo to list '{list.DefaultViewUrl}'... ");

                // Add the HeaderLogo field to the list.
                var addresseeListField = list.Fields["Addressee"];
                addresseeListField.Required = false;
                addresseeListField.Update();

                Console.Write("Done\n");
            }
        }
    }
}
