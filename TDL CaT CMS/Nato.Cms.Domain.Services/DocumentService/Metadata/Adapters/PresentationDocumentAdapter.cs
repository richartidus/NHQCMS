using System;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Extensions.OpenXml;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters
{
    /// <summary>
    /// Adapter to work with metadata within a <see cref="PresentationDocument"/>.
    /// </summary>
    internal class PresentationDocumentAdapter : CommonOpenXmlAdapter<PresentationDocument>, IMetadataAdapter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PresentationDocumentAdapter"/> class.
        /// </summary>
        /// <param name="document">Presentation containing metadata to work with.</param>
        public PresentationDocumentAdapter(PresentationDocument document)
            : base(document)
        {
        }

        /// <summary>
        /// Gets a value indicating whether the adapter modifies the stream.
        /// </summary>
        public bool ModifiesStream => true;

        /// <summary>
        /// Sets the Title metadata.
        /// </summary>
        /// <param name="title">New value for the metadata.</param>
        public override void SetTitle(string title)
        {
            base.SetTitle(title);
            Package.SetValueOfShapesByName("Document Title", title);
        }

        /// <summary>
        /// Sets the DocumentNumber metadata.
        /// </summary>
        /// <param name="documentNumber">New value for the metadata.</param>
        public override void SetDocumentNumber(string documentNumber)
        {
            base.SetDocumentNumber(documentNumber);
            Package.SetValueOfShapesByName("Document Number", documentNumber);
        }

        /// <summary>
        /// Sets the Classification metadata.
        /// </summary>
        /// <param name="classification">New value for the metadata.</param>
        public override void SetClassification(string classification)
        {
            base.SetClassification(classification);
            UpdateClassificationReleasabilityShape();
        }

        /// <summary>
        /// Sets the Releasability metadata.
        /// </summary>
        /// <param name="releasability">New value for the metadata.</param>
        public override void SetReleasability(string releasability)
        {
            base.SetReleasability(releasability);
            UpdateClassificationReleasabilityShape();
        }

        /// <summary>
        /// Sets the DocumentDate metadata.
        /// </summary>
        /// <param name="date">New value for the metadata.</param>
        public override void SetDocumentDate(DateTime date)
        {
            base.SetDocumentDate(date);
            Package.SetValueOfShapesByName("Document Date", date.ToString("d"));
        }

        /// <summary>
        /// Sets the Document References metadata.
        /// </summary>
        /// <param name="documentWithReferences">
        /// Document containing references to get the new value for the metadata from.
        /// </param>
        public void SetDocumentReferences(Ac322Document documentWithReferences)
        {
            // Do nothing; not stored in presentation.
        }

        /// <summary>
        /// Sets the Document Annexes and Enclosures metadata.
        /// </summary>
        /// <param name="documentWithAnnexesEnclosures">New value for the metadata.</param>
        public void SetDocumentAnnexesEnclosures(Ac322Document documentWithAnnexesEnclosures)
        {
            // Do nothing; not stored in presentation.
        }

        /// <summary>
        /// Sets the HeaderLogo metadata.
        /// </summary>
        /// <param name="headerLogo">New value for the metadata.</param>
        public void SetHeaderLogo(ImsHeaderLogo headerLogo)
        {
            // Do nothing; not stored in presentation.
        }

        /// <summary>
        /// Sets the AssociatedChangeProposals metadata.
        /// </summary>
        /// <param name="parentChangeProposal">Change proposal containing group of change proposals.</param>
        public void SetAssociatedChangeProposals(ChangeProposal parentChangeProposal)
        {
            // Do nothing; not stored in presentation.
        }

        /// <summary>
        /// Sets the Movements metadata.
        /// </summary>
        /// <param name="changeProposal">Change proposal to get the new value for the metadata from.</param>
        public void SetMovements(ChangeProposal changeProposal)
        {
            // Do nothing; not stored in presentation.
        }

        /// <summary>
        /// Sets the CoordinatedImplementation metadata.
        /// </summary>
        /// <param name="required">New value for the metadata.</param>
        public void SetCoordinatedImplementation(bool required)
        {
            // Do nothing; not stored in presentation.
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
            // Do nothing; not stored in presentation.
        }

        /// <summary>
        /// Updates the classification / releasability shape.
        /// </summary>
        private void UpdateClassificationReleasabilityShape()
        {
            const string classificationReleasabilityShapeName = "Classification / Releasability";

            var classificationReleasabilityText = $"{GetClassification().ToUpper()}\n{GetReleasability()}";
            Package.SetValueOfShapesByName(classificationReleasabilityShapeName, classificationReleasabilityText);
        }
    }
}
