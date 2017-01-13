using System;
using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DgwmRevision.thing;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters
{
    /// <summary>
    /// Interface for adapters that work with OpenXML metadata.
    /// </summary>
    internal interface IOpenXmlMetadataAdapter
    {
        /// <summary>
        /// Gets the value of a SharePoint server property.
        /// </summary>
        /// <param name="property">Name of the property to get the value of.</param>
        /// <returns>Value of requested property.</returns>
        /// <remarks>
        /// Server properties are the metadata values shown in SharePoint libraries and within the File menu of Office
        /// applications.
        /// </remarks>
        string GetServerProperty(string property);

        /// <summary>
        /// Sets the value of a SharePoint server property.
        /// </summary>
        /// <param name="property">Name of the property to get the value of.</param>
        /// <param name="value">New value for the property.</param>
        /// <remarks>
        /// Server properties are the metadata values shown in SharePoint libraries and within the File menu of Office
        /// applications.
        /// </remarks>
        void SetServerProperty(string property, string value);

        /// <summary>
        /// Gets the title of the package.
        /// </summary>
        /// <returns>Title of the package.</returns>
        string GetTitle();

        /// <summary>
        /// Sets the title of the package.
        /// </summary>
        /// <param name="title">New title for the package.</param>
        void SetTitle(string title);

        void SetDocumentNumber(string documentNumber);

        string GetClassificiation();

        void SetClassification(string classification);

        string GetReleasability();

        void SetReleasability(string releasability);

        void SetDocumentDate(DateTime date);

        void SetDocumentReferences(IEnumerable<Ac322DocumentReference> references);

        void SetDocumentAnnexesEnclosurse(Ac322AnnexEnclosureHolder annexesEnclosures);

        void SetHeaderLogo(ImsHeaderLogo headerLogo);

        void SetAssociatedChangeProposals(ChangeProposal parentChangeProposal);

        void SetMovements(ChangeProposal changeProposal);

        void SetCoordinatedImplementation(bool required);

        void SetPageCount();

        void CommitChangesAndClose();
    }
}
