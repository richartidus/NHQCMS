using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters
{
    /// <summary>
    /// Adapter to work with metadata within a <see cref="SpreadsheetDocument"/>.
    /// </summary>
    internal class SpreadsheetDocumentAdapter : CommonOpenXmlAdapter<SpreadsheetDocument>, IMetadataAdapter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SpreadsheetDocumentAdapter"/> class.
        /// </summary>
        /// <param name="document">Document containing metadata to work with.</param>
        public SpreadsheetDocumentAdapter(SpreadsheetDocument document)
            : base(document)
        {
        }

        /// <summary>
        /// Gets a value indicating whether the adapter modifies the stream.
        /// </summary>
        public bool ModifiesStream => true;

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
            SetServerProperty("DocumentAnnexes", documentWithAnnexesEnclosures.FormattedAnnexes());
            SetServerProperty("DocumentEnclosures", documentWithAnnexesEnclosures.FormattedEnclosures());
        }

        /// <summary>
        /// Sets the HeaderLogo metadata.
        /// </summary>
        /// <param name="headerLogo">New value for the metadata.</param>
        public void SetHeaderLogo(ImsHeaderLogo headerLogo)
        {
            // Do nothing; not stored in spreadsheet.
        }

        /// <summary>
        /// Sets the AssociatedChangeProposals metadata.
        /// </summary>
        /// <param name="parentChangeProposal">Change proposal containing group of change proposals.</param>
        public void SetAssociatedChangeProposals(ChangeProposal parentChangeProposal)
        {
            // Do nothing; not stored in spreadsheet.
        }

        /// <summary>
        /// Sets the Movements metadata.
        /// </summary>
        /// <param name="changeProposal">Change proposal to get the new value for the metadata from.</param>
        public void SetMovements(ChangeProposal changeProposal)
        {
            // Do nothing; not stored in spreadsheet.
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
        /// Sets the Document SignatureBlock1 metadata.
        /// </summary>
        /// <param name="value">
        /// Value for the metadata.
        /// </param>
        public void SetSignatureBlock1(string value)
        {
            // Do nothing; not stored in SharePoint metadata.
        }

        /// <summary>
        /// Sets the Document SignatureBlock2 metadata.
        /// </summary>
        /// <param name="value">
        /// Value for the metadata.
        /// </param>
        public void SetSignatureBlock2(string value)
        {
            // Do nothing; not stored in SharePoint metadata.
        }

        /// <summary>
        /// Update the page count.
        /// </summary>
        public void UpdatePageCount()
        {
            // Do nothing; not stored in spreadsheet.
        }
    }
}
