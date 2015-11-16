using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.DocumentCreation.DgwmCreators
{
    public class Ac322DocumentCreator : BaseDgwmDocumentCreator
    {
        public Ac322DocumentCreator(ClientContext sharePointContext, string sharePointContentTypeId, Document document) : base(sharePointContext, sharePointContentTypeId, document)
        {
        }

        protected override Dictionary<string, string> GetAdditionalProperties()
        {
            var ac322Document = Document as Ac322Document;

            if (ac322Document == null)
            {
                throw new NullReferenceException(
                    "Document associated with the revision could not be cast to an Ac322Document type.");
            }

            var properties = new Dictionary<string, string>
            {
                { "ActionOfficerName", ac322Document.ActionOfficer.FirstName },
                { "DocumentNumbers", ac322Document.DocumentNumber },
                { "DocumentSubject", ac322Document.Title },
                { "GroupIdentification", ac322Document.SubmittedTo().Name },
                { "OriginalLanguage", "English" },
                { "SignatureBlock", "Signature Block" },
                { "SignatureHeader", "Signature Header" }
            };

            return properties;
        }
    }
}
