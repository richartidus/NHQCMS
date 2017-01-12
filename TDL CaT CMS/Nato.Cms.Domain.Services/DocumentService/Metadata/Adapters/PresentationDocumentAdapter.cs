using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Nato.Cms.Domain.Services.DocumentService.Extensions.OpenXml;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DgwmRevision.thing;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters
{
    internal class PresentationDocumentAdapter
        : CommonOpenXmlAdapter<PresentationDocument>, IOpenXmlMetadataAdapter
    {
        public PresentationDocumentAdapter(PresentationDocument document)
            : base(document)
        {
        }

        public override void SetTitle(string title)
        {
            base.SetTitle(title);
            Package.SetValueOfShapesByName("Document Title", title);
        }

        public void SetDocumentReferences(IEnumerable<Ac322DocumentReference> references)
        {
            throw new NotImplementedException();
        }

        public void SetDocumentAnnexesEnclosurse(Ac322AnnexEnclosureHolder annexesEnclosures)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Generates a formatted references string.
        /// </summary>
        /// <returns>Formatted references string.</returns>
        public string FormattedReferences(IEnumerable<Ac322DocumentReference> references)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Sets the AC/322 logo in the document header.
        /// </summary>
        /// <param name="headerDocumentPart">Header document part to update.</param>
        public void SetHeaderLogo(ImsHeaderLogo logo)
        {
            throw new NotImplementedException();
        }

        public void SetAssociatedChangeProposals(ChangeProposal parentChangeProposal)
        {
            throw new NotImplementedException();
        }

        public void SetMovements(ChangeProposal changeProposal)
        {
            throw new NotImplementedException();
        }

        public void SetCoordinatedImplementation(bool required)
        {
            throw new NotImplementedException();
        }

        public void SetPageCount()
        {
            throw new NotImplementedException();
        }
    }
}
