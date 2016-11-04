using System;
using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Nato.Cms.SharePointIntegration.Upgrades.Actions
{
    /// <summary>
    /// Upgrade action that sets Addressee fields to be optional in content types and lists.
    /// </summary>
    public class SetAddresseeOptional : IUpgradeAction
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

            Console.WriteLine($"Beginning setting Addressee fields to optional in '{siteUpgradingFeature}'...");

            // Set the fields to be optional on content types and lists.
            SetAddresseeOptionalOnSiteContentTypes(siteUpgradingFeature.RootWeb);
            SetAddresseeOptionalOnLists(siteUpgradingFeature.AllWebs);

            Console.WriteLine($"Finished setting Addressee fields to optional in '{siteUpgradingFeature}'.");
        }

        /// <summary>
        /// Sets the Addressee field to optional on site content types.
        /// </summary>
        /// <param name="rootWeb">The root <see cref="SPWeb"/> containing the content types.</param>
        /// <remarks>Also update the field on children of the content types.</remarks>
        private void SetAddresseeOptionalOnSiteContentTypes(SPWeb rootWeb)
        {
            Console.WriteLine($"Setting Addressee field to optional on site content types...");

            // Iterate over all site content types in the root web.
            foreach (SPContentType contentType in rootWeb.ContentTypes)
            {
                // Check if addressee field exists in content type.
                var addresseeField = contentType.FieldLinks["Addressee"];
                if (addresseeField != null)
                {
                    // Content type has addressee field. Set to optional and update type, including child types.
                    Console.Write($"Setting Addressee to optional in content type '{contentType.Name}'... ");

                    addresseeField.Required = false;
                    contentType.UpdateIncludingSealedAndReadOnly(true);

                    Console.Write("Done\n");
                }
            }
        }

        /// <summary>
        /// Sets the Addressee field to optional on all lists.
        /// </summary>
        /// <param name="allWebs">
        /// Collection of all <see cref="SPWeb"/>s within the site the feature being upgraded is in.
        /// </param>
        /// <remarks>Only updates the PublishedRevisions and DraftRevisions lists.</remarks>
        private void SetAddresseeOptionalOnLists(IEnumerable<SPWeb> allWebs)
        {
            // Set the IDs of the list templates that need to be upgraded.
            const int draftRevisionsListTemplateId = 15001;
            const int publishedRevisionsListTemplateId = 15002;

            Console.WriteLine($"Setting Addressee field to optional on lists...");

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
                Console.Write($"Setting Addressee to optional in list '{list.DefaultViewUrl}'... ");

                // Set the Addressee field to be optional in the list.
                var addresseeListField = list.Fields["Addressee"];
                addresseeListField.Required = false;
                addresseeListField.Update();

                Console.Write("Done\n");
            }
        }
    }
}
