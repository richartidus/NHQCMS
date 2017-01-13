using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DgwmRevision.thing;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters
{
    internal class OtherAdapter : IMetadataAdapter
    {
        private readonly File _sharePointfile;

        public OtherAdapter(File sharePointfile)
        {
            sharePointfile.Context.Load(sharePointfile.ListItemAllFields);
            sharePointfile.Context.ExecuteQuery();
            _sharePointfile = sharePointfile;
        }

        public string GetServerProperty(string property)
        {
            return _sharePointfile.ListItemAllFields[property]?.ToString();
        }

        public void SetServerProperty(string property, string value)
        {
            _sharePointfile.ListItemAllFields[property] = value;
        }

        public string GetTitle()
        {
            return GetServerProperty("Title");
        }

        public void SetTitle(string title)
        {
            SetServerProperty("Title", title);
        }

        public void SetDocumentNumber(string documentNumber)
        {
            SetServerProperty("DocumentNumber", documentNumber);
        }

        public string GetClassificiation()
        {
            return GetServerProperty("Classification");
        }

        public void SetClassification(string classification)
        {
            SetServerProperty("Classification", classification);
        }

        public string GetReleasability()
        {
            return GetServerProperty("Releasability");
        }

        public void SetReleasability(string releasability)
        {
            SetServerProperty("Releasability", releasability);
        }

        public void SetDocumentDate(DateTime date)
        {
            SetServerProperty("DocumentDate", date.ToString("s") + "Z");
        }

        public void SetDocumentReferences(IEnumerable<Ac322DocumentReference> references)
        {
            SetServerProperty("DocumentReferences", FormattedReferences(references));
        }

        public void SetDocumentAnnexesEnclosurse(Ac322AnnexEnclosureHolder annexesEnclosures)
        {
            //SetServerProperty("DocumentAnnexes", FormattedReferences(annexesEnclosures.Annexes));
            //SetServerProperty("DocumentEnclosures", FormattedReferences(annexesEnclosures.Annexes));
        }

        public void SetHeaderLogo(ImsHeaderLogo headerLogo)
        {
            // Do nothing; not stored in SharePoint metadata.
        }

        public void SetAssociatedChangeProposals(ChangeProposal parentChangeProposal)
        {
            // Do nothing; not stored in SharePoint metadata.
        }

        public void SetMovements(ChangeProposal changeProposal)
        {
            // Do nothing; not stored in SharePoint metadata.
        }

        public void SetCoordinatedImplementation(bool required)
        {
            SetServerProperty("CoordinatedImplementation", required.ToString().ToLower());
        }

        public void SetPageCount()
        {
            // Do nothing; not stored in SharePoint metadata.
        }

        public void CommitChangesAndClose()
        {
            _sharePointfile.ListItemAllFields.Update();
            _sharePointfile.Context.ExecuteQuery();
        }

        /// <summary>
        /// Generates a formatted references string.
        /// </summary>
        /// <returns>Formatted references string.</returns>
        private string FormattedReferences(IEnumerable<Ac322DocumentReference> references)
        {
            var returnValue = new StringBuilder();

            references = references.OrderBy(reference => reference.Position);
            foreach (var reference in references)
            {
                if (reference.Id != references.Last().Id)
                {
                    returnValue.AppendLine(reference.AttachedRevision.DocumentNumberForRevision);
                }
                else
                {
                    // This is the last reference, don't append a new line.
                    returnValue.Append(reference.AttachedRevision.DocumentNumberForRevision);
                }
            }

            return returnValue.ToString();
        }
    }
}
