using System;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters
{
    /// <summary>
    /// Interface for adapters that work with OpenXML metadata.
    /// </summary>
    public interface IMetadataAdapter
    {
        /// <summary>
        /// Gets a value indicating whether the adapter modifies the stream.
        /// </summary>
        bool ModifiesStream { get; }

        /// <summary>
        /// Gets the value of a SharePoint server property.
        /// </summary>
        /// <param name="property">Name of the property to get the value of.</param>
        /// <returns>Value of requested property.</returns>
        string GetServerProperty(string property);

        /// <summary>
        /// Sets the value of a SharePoint server property.
        /// </summary>
        /// <param name="property">Name of the property to get the value of.</param>
        /// <param name="value">New value for the property.</param>
        void SetServerProperty(string property, string value);

        /// <summary>
        /// Gets the Title metadata.
        /// </summary>
        /// <returns>Value of the metadata.</returns>
        string GetTitle();

        /// <summary>
        /// Sets the Title metadata.
        /// </summary>
        /// <param name="title">New value for the metadata.</param>
        void SetTitle(string title);

        /// <summary>
        /// Sets the DocumentNumber metadata.
        /// </summary>
        /// <param name="documentNumber">New value for the metadata.</param>
        void SetDocumentNumber(string documentNumber);

        /// <summary>
        /// Gets the Classification metadata.
        /// </summary>
        /// <returns>Value of the metadata.</returns>
        string GetClassification();

        /// <summary>
        /// Sets the Classification metadata.
        /// </summary>
        /// <param name="classification">New value for the metadata.</param>
        void SetClassification(string classification);

        /// <summary>
        /// Gets the Releasability metadata.
        /// </summary>
        /// <returns>Value of the metadata.</returns>
        string GetReleasability();

        /// <summary>
        /// Sets the Releasability metadata.
        /// </summary>
        /// <param name="releasability">New value for the metadata.</param>
        void SetReleasability(string releasability);

        /// <summary>
        /// Sets the DocumentDate metadata.
        /// </summary>
        /// <param name="date">New value for the metadata.</param>
        void SetDocumentDate(DateTime date);

        /// <summary>
        /// Sets the Created metadata.
        /// </summary>
        /// <param name="date">New value for the metadata.</param>
        void SetCreatedDate(DateTime date);

        /// <summary>
        /// Sets the Document References metadata.
        /// </summary>
        /// <param name="documentWithReferences">
        /// Document containing references to get the new value for the metadata from.
        /// </param>
        void SetDocumentReferences(Ac322Document documentWithReferences);

        /// <summary>
        /// Sets the 2nd Signature Block. metadata.
        /// </summary>
        /// <param name="value">
        /// Signature string.
        /// </param>
        void SetSignatureBlock1(string value);

        /// <summary>
        /// Sets the 3rd Signature Block. metadata.
        /// </summary>
        /// <param name="value">
        /// Signature string.
        /// </param>
        void SetSignatureBlock2(string value);

        /// <summary>
        /// Sets the Document Annexes and Enclosures metadata.
        /// </summary>
        /// <param name="documentWithAnnexesEnclosures">New value for the metadata.</param>
        void SetDocumentAnnexesEnclosures(Ac322Document documentWithAnnexesEnclosures);

        /// <summary>
        /// Sets the HeaderLogo metadata.
        /// </summary>
        /// <param name="headerLogo">New value for the metadata.</param>
        void SetHeaderLogo(ImsHeaderLogo headerLogo);

        /// <summary>
        /// Sets the AssociatedChangeProposals metadata.
        /// </summary>
        /// <param name="parentChangeProposal">Change proposal containing group of change proposals.</param>
        void SetAssociatedChangeProposals(ChangeProposal parentChangeProposal);

        /// <summary>
        /// Sets the Movements metadata.
        /// </summary>
        /// <param name="changeProposal">Change proposal to get the new value for the metadata from.</param>
        void SetMovements(ChangeProposal changeProposal);

        /// <summary>
        /// Sets the CoordinatedImplementation metadata.
        /// </summary>
        /// <param name="required">New value for the metadata.</param>
        void SetCoordinatedImplementation(bool required);

        /// <summary>
        /// Sets the <see cref="ConfigurationItem"/> type.
        /// </summary>
        /// <param name="configurationItem">The <see cref="ConfigurationItem"/> type to use.</param>
        void SetConfigurationItemType(ConfigurationItem configurationItem);

        /// <summary>
        /// Update the page count.
        /// </summary>
        void UpdatePageCount();

        /// <summary>
        /// Saves metadata changes and closes any files used.
        /// </summary>
        /// <remarks>Must be called after changing all metadata properties.</remarks>
        void CommitChangesAndClose();
    }
}
