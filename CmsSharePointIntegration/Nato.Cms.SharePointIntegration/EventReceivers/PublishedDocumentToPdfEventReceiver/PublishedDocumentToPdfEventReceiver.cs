using Microsoft.SharePoint;
using Nato.Cms.SharePointIntegration.Exceptions;
using Nato.Cms.SharePointIntegration.Services;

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
                var userToken = eventProperties.OriginatingUserToken;
                var fileConverter = new SpFileDocumentConverter(itemFile, eventProperties.OriginatingUserToken);

                var pdfStream = fileConverter.ConvertToPdf();
                var pdfUrl = fileConverter.GenerateUrlForPdf();

                var createdPdfFile = eventProperties.List.RootFolder.Files.Add(pdfUrl, pdfStream);
                CopyCmsProperties(itemFile, createdPdfFile);

                eventProperties.ListItem.Delete();
            }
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