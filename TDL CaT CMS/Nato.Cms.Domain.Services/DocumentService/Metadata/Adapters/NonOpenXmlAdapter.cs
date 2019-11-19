using System;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Models;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters
{
    /// <summary>
    /// Adapter to work with metadata within a file that is not an <see cref="OpenXmlPackage"/>.
    /// </summary>
    /// <remarks>This adapter reads/writes metadata directly from/to a SharePoint file.</remarks>
    internal class NonOpenXmlAdapter : IMetadataAdapter
    {
        /// <summary>
        /// SharePoint file containing metadata to work with.
        /// </summary>
        private readonly File _sharePointFile;

        /// <summary>
        /// Initializes a new instance of the <see cref="NonOpenXmlAdapter"/> class.
        /// </summary>
        /// <param name="sharePointFile">SharePoint file containing metadata to work with.</param>
        public NonOpenXmlAdapter(File sharePointFile)
        {
            if (sharePointFile == null)
            {
                throw new NotSupportedException(
                    $"Cannot sync metadata of non-OpenXML documents when {nameof(_sharePointFile)} is null.");
            }

            // Load the metadata (ListItemAllFields) from the SharePoint file so it can be manipulated.
            sharePointFile.Context.Load(sharePointFile.ListItemAllFields);
            sharePointFile.Context.ExecuteQuery();

            _sharePointFile = sharePointFile;
        }

        /// <summary>
        /// Gets a value indicating whether the adapter modifies the stream.
        /// </summary>
        public bool ModifiesStream => false;

        /// <summary>
        /// Gets the value of a SharePoint server property.
        /// </summary>
        /// <param name="property">Name of the property to get the value of.</param>
        /// <returns>Value of requested property.</returns>
        public string GetServerProperty(string property)
        {
            return _sharePointFile.ListItemAllFields[property]?.ToString();
        }

        /// <summary>
        /// Sets the value of a SharePoint server property.
        /// </summary>
        /// <param name="property">Name of the property to get the value of.</param>
        /// <param name="value">New value for the property.</param>
        public void SetServerProperty(string property, string value)
        {
            _sharePointFile.ListItemAllFields[property] = value;
        }

        /// <summary>
        /// Gets the Title metadata.
        /// </summary>
        /// <returns>Value of the metadata.</returns>
        public string GetTitle()
        {
            return GetServerProperty("Title");
        }

        /// <summary>
        /// Sets the Title metadata.
        /// </summary>
        /// <param name="title">New value for the metadata.</param>
        public void SetTitle(string title)
        {
            SetServerProperty("Title", title);
        }

        /// <summary>
        /// Sets the DocumentNumber metadata.
        /// </summary>
        /// <param name="documentNumber">New value for the metadata.</param>
        public void SetDocumentNumber(string documentNumber)
        {
            SetServerProperty("DocumentNumber", documentNumber);
        }

        /// <summary>
        /// Gets the Classification metadata.
        /// </summary>
        /// <returns>Value of the metadata.</returns>
        public string GetClassification()
        {
            return GetServerProperty("Classification");
        }

        /// <summary>
        /// Sets the Classification metadata.
        /// </summary>
        /// <param name="classification">New value for the metadata.</param>
        public void SetClassification(string classification)
        {
            SetServerProperty("Classification", classification);
        }

        /// <summary>
        /// Gets the Releasability metadata.
        /// </summary>
        /// <returns>Value of the metadata.</returns>
        public string GetReleasability()
        {
            return GetServerProperty("Releasability");
        }

        /// <summary>
        /// Sets the Releasability metadata.
        /// </summary>
        /// <param name="releasability">New value for the metadata.</param>
        public void SetReleasability(string releasability)
        {
            SetServerProperty("Releasability", releasability);
        }

        /// <summary>
        /// Sets the DocumentDate metadata.
        /// </summary>
        /// <param name="date">New value for the metadata.</param>
        public void SetDocumentDate(DateTime date)
        {
            SetServerProperty("DocumentDate", date.ToString("s") + "Z");
        }

        /// <summary>
        /// Sets the Document References metadata.
        /// </summary>
        /// <param name="documentWithReferences">
        /// Document containing references to get the new value for the metadata from.
        /// </param>
        public void SetDocumentReferences(Ac322Document documentWithReferences)
        {
            SetServerProperty("DocumentReferences", documentWithReferences.FormattedReferences());
        }

        /// <summary>
        /// Sets the Document Annexes and Enclosures metadata.
        /// </summary>
        /// <param name="documentWithAnnexesEnclosures">New value for the metadata.</param>
        public void SetDocumentAnnexesEnclosures(Ac322Document documentWithAnnexesEnclosures)
        {
            // Do nothing; not stored in SharePoint metadata.
        }

        /// <summary>
        /// Sets the 2nd Signature Block. metadata.
        /// </summary>
        /// <param name="value">
        /// Signature string.
        /// </param>
        public void SetSignatureBlock1(string value)
        {
            // Do nothing; not stored in SharePoint metadata.
        }

        /// <summary>
        /// Sets the 3rd Signature Block. metadata.
        /// </summary>
        /// <param name="value">
        /// Signature string.
        /// </param>
        public void SetSignatureBlock2(string value)
        {
            // Do nothing; not stored in SharePoint metadata.
        }

        /// <summary>
        /// Sets the HeaderLogo metadata.
        /// </summary>
        /// <param name="headerLogo">New value for the metadata.</param>
        public void SetHeaderLogo(ImsHeaderLogo headerLogo)
        {
            // Do nothing; not stored in SharePoint metadata.
        }

        /// <summary>
        /// Sets the AssociatedChangeProposals metadata.
        /// </summary>
        /// <param name="parentChangeProposal">Change proposal containing group of change proposals.</param>
        public void SetAssociatedChangeProposals(ChangeProposal parentChangeProposal)
        {
            // Do nothing; not stored in SharePoint metadata.
        }

        /// <summary>
        /// Sets the Movements metadata.
        /// </summary>
        /// <param name="changeProposal">Change proposal to get the new value for the metadata from.</param>
        public void SetMovements(ChangeProposal changeProposal)
        {
            // Do nothing; not stored in SharePoint metadata.
        }

        /// <summary>
        /// Sets the CoordinatedImplementation metadata.
        /// </summary>
        /// <param name="required">New value for the metadata.</param>
        public void SetCoordinatedImplementation(bool required)
        {
            SetServerProperty("CoordinatedImplementation", required.ToString().ToLower());
        }

        /// <summary>
        /// Sets the <see cref="ConfigurationItem"/> type.
        /// </summary>
        /// <param name="configurationItem">The <see cref="ConfigurationItem"/> type to use.</param>
        public void SetConfigurationItemType(ConfigurationItem configurationItem)
        {
            // Do nothing; not stored in SharePoint metadata.
        }

        /// <summary>
        /// Sets the Created metadata.
        /// </summary>
        public void SetCreatedDate(DateTime date)
        {
            // Do nothing; not stored in SharePoint metadata.
        }

        /// <summary>
        /// Update the page count.
        /// </summary>
        public void UpdatePageCount()
        {
            // Do nothing; not stored in SharePoint metadata.
        }

        /// <summary>
        /// Saves metadata changes and closes any files used.
        /// </summary>
        /// <remarks>Must be called after changing all metadata properties.</remarks>
        public void CommitChangesAndClose()
        {
            _sharePointFile.ListItemAllFields.Update();
            _sharePointFile.Context.ExecuteQuery();
        }
    }
}
