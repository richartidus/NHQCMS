using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.DocumentCreation.CapabilityTeamCreators
{
    public class BaseCapabilityTeamDocumentCreator : BaseDocumentCreator
    {
        public BaseCapabilityTeamDocumentCreator(ClientContext sharePointContext, string sharePointContentTypeId, Document document)
            : base(sharePointContext, sharePointContentTypeId, document) { }

        protected override Dictionary<string, string> GetAdditionalProperties()
        {
            var additionalProperties = new Dictionary<string, string>
            {
                { "DocumentNumber", Document.DocumentNumber },
                { "Meeting", Document.GetRevision(Document.RevisionNumber).Meeting.Number.ToString() },
                { "Revision", Document.RevisionNumber.ToString() },
                { "Originator", Document.Originator.Abbreviation }
            };

            return additionalProperties;
        }
    }
}
