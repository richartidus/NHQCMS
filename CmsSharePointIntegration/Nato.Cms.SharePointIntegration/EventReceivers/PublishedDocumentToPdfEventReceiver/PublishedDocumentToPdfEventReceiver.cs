using Microsoft.Office.Word.Server.Conversions;
using Microsoft.Office.Word.Server.Service;
using Microsoft.SharePoint;
using Nato.Cms.SharePointIntegration.Exceptions;
using Nato.Cms.SharePointIntegration.Services;
using System;
using System.Linq;

namespace Nato.Cms.SharePointIntegration.EventReceivers.PublishedDocumentToPdfEventReceiver
{
    /// <summary>
    /// Event handler that converts supported files to a PDF when uploaded to a Published Revisions library.
    /// </summary>
    public class PublishedDocumentToPdfEventReceiver : SPItemEventReceiver
    {
        /// <summary>
        /// Properties containing metadata to copy from original file to PDF converted files.
        /// </summary>
        private static readonly string[] CmsContentTypeProperties = new string[]
        {
            // Base SP properties
            "vti_title",                 "ContentTypeId",

            // Capability team properties
            "DocumentGroup",             "Classification",
            "NatoEffectiveDate",         "DocumentDate",
            "Originator",                "Meeting",
            "ConfigurationItemVersion",  "DocumentNumber",
            "Releasability",             "NationalCode",
            "CoordinatedImplementation", "Revision",

            // DGWM properties
            "ActionOfficerName",         "Addressee",
            "CopyTo",                    "DocumentAnnexes",
            "DocumentAttachments",       "DocumentEnclosures",
            "DocumentFrom",              "DocumentNumbers",
            "DocumentReferences",        "DocumentSubject",
            "DocumentTo",                "DowngradeInstructions",
            "GroupIdentification",       "OriginalLanguage",
            "SignatureBlock",            "SignatureHeader",
            "SilenceProcedure",          "Ac322DocumentType"
        };

        /// <summary>
        /// Called when an item has been added to a Published Revisions library.
        /// </summary>
        /// <param name="eventProperties">Properties of the triggering event.</param>
        public override void ItemAdded(SPItemEventProperties eventProperties)
        {
            base.ItemAdded(eventProperties);

            var itemFile = eventProperties.ListItem.File;
            if (SpFileDocumentConverter.CanConvertFile(itemFile))
            {
                // Create the SyncConverter that will process the PDF conversion.
                var userToken = eventProperties.OriginatingUserToken;
                var wordServiceApplicationProxy = GetWordServiceApplicationProxy(eventProperties.Site);
                var syncConverter = GetSyncConverter(userToken, wordServiceApplicationProxy);

                var fileConverter = new SpFileDocumentConverter(itemFile, syncConverter);

                var pdfStream = fileConverter.ConvertToPdf();
                var pdfUrl = fileConverter.GenerateUrlForPdf();

                var createdPdfFile = eventProperties.List.RootFolder.Files.Add(pdfUrl, pdfStream);
                CopyCmsProperties(itemFile, createdPdfFile);
            }
        }

        /// <summary>
        /// Gets a <see cref="WordServiceApplicationProxy"/> for a <see cref="SPSite"/>.
        /// </summary>
        /// <param name="site">Site to get the proxy from.</param>
        /// <returns>Found proxy.</returns>
        private static WordServiceApplicationProxy GetWordServiceApplicationProxy(SPSite site)
        {
            var wordServiceApplicationProxy = site
                .WebApplication
                .ServiceApplicationProxyGroup
                .Proxies
                .OfType<WordServiceApplicationProxy>()
                .FirstOrDefault();

            if (wordServiceApplicationProxy == null)
            {
                throw new Exception($"Unable to find a {nameof(WordServiceApplicationProxy)} on site at '{site.Url}'");
            }

            return wordServiceApplicationProxy;
        }

        /// <summary>
        /// Creates a new instance of SyncConverter that runs in the context of the passed user token.
        /// </summary>
        /// <param name="userToken">SharePoint user token to run the SyncConverter with.</param>
        /// <param name="wordServiceApplicationProxy">Proxy to the word service application that will perform conversions.</param>
        /// <returns>Initialised instance of SyncConverter for passed token.</returns>
        private static SyncConverter GetSyncConverter(SPUserToken userToken, WordServiceApplicationProxy wordServiceApplicationProxy)
        {
            var syncConverter = new SyncConverter(wordServiceApplicationProxy)
            {
                UserToken = userToken
            };

            return syncConverter;
        }

        /// <summary>
        /// Copies properties used by the NATO CMS.
        /// </summary>
        /// <param name="sourceFile">File to copy properties from.</param>
        /// <param name="destinationFile">File to copy properties to.</param>
        private void CopyCmsProperties(SPFile sourceFile, SPFile destinationFile)
        {
            foreach (var property in CmsContentTypeProperties)
            {
                try
                {
                    CopyProperty(sourceFile, destinationFile, property);
                }
                catch (MissingPropertyException)
                {
                    // Content types do not have every property, so this is expected.
                }
            }

            destinationFile.Update();
        }

        /// <summary>
        /// Copies a property from one SPFile to another.
        /// The Update() method on the destination file must be called afterwards to commit changes.
        /// </summary>
        /// <param name="sourceFile">The file to copy the property from.</param>
        /// <param name="destinationFile">The file to copy the property to.</param>
        /// <param name="property">The key name of the property to copy.</param>
        /// <exception cref="MissingPropertyException">Thrown if property does not exist in the source file.</exception>
        private void CopyProperty(SPFile sourceFile, SPFile destinationFile, string property)
        {
            if (!sourceFile.Properties.ContainsKey(property))
            {
                throw new MissingPropertyException(string.Format("Property '{0}' does not exist in source file.", property));
            }

            destinationFile.Properties[property] = sourceFile.Properties[property];
        }
    }
}